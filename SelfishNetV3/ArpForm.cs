using AdvancedDataGridView;
using PcapNet;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace SelfishNetv3
{
#pragma warning disable  // Falta el comentario XML para el tipo o miembro visible públicamente
    public delegate void delegateOnNewPC(PC pc);

    public delegate void DelUpdateName(PC pc, string str);

    public partial class ArpForm : Form
    {
        public int timerStatCount;
        public Driver driver;
        public PcList pcs;
        public CArp cArp;
        public CAdapter cAdapter;
        public byte[] routerIP;
        public NetworkInterface nicNet;
        public static ArpForm instance;
        public int currentLimit = 0;

        // Thread-safe UI batching queues (eliminates UI freeze & AB-BA deadlock on large networks)
        private readonly object uiQueueLock = new object();
        private readonly Queue<PC> pendingAddQueue = new Queue<PC>();
        private readonly Queue<PC> pendingRemoveQueue = new Queue<PC>();
        private readonly Queue<KeyValuePair<PC, string>> pendingNameQueue = new Queue<KeyValuePair<PC, string>>();
        private readonly Dictionary<string, TreeGridNode> ipToNodeMap = new Dictionary<string, TreeGridNode>();

        // Bounded DNS worker pool (prevents ThreadPool exhaustion & race conditions)
        private readonly object dnsQueueLock = new object();
        private readonly Queue<PC> dnsQueue = new Queue<PC>();
        private int activeDnsWorkers = 0;
        private const int MaxConcurrentDnsWorkers = 4;
        private const int MaxAddsPerUiTick = 40;
        private volatile int sessionGeneration = 0;

        // Non-overlapping background packet senders
        private int isSpoofSending = 0;
        private int isPingSending = 0;
        private bool isUpdatingUi = false;
        private bool isRedirectingActive = false;

        private bool first_start;
        private bool minimized;
        private string[] args = Environment.GetCommandLineArgs();

        public ArpForm()
        {
            InitializeComponent();
            ArpForm.instance = this;
            this.timerStatCount = 0;
            this.driver = new Driver();
        }

        public void licenseAccepted()
        {
            if (!this.driver.create())
            {
                MessageBox.Show("Không thể cài đặt/khởi tạo driver mạng. Vui lòng chạy ứng dụng bằng quyền Administrator!",
                    "Lỗi quyền quản trị", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (this == null)
                    return;
                this.Dispose();
            }
            else
            {
                CAdapter cadapter = new CAdapter();
                this.cAdapter = cadapter;
                if (!minimized) cadapter.Show((IWin32Window)this);
            }
        }

        private void ClearPendingQueues()
        {
            lock (uiQueueLock)
            {
                pendingAddQueue.Clear();
                pendingRemoveQueue.Clear();
                pendingNameQueue.Clear();
            }
            lock (dnsQueueLock)
            {
                dnsQueue.Clear();
            }
        }

        private void StopActiveSession(bool unspoof)
        {
            Interlocked.Increment(ref sessionGeneration);

            this.timer1.Stop();
            this.timer2.Stop();
            this.timerSpoof.Stop();
            this.timerUiFlush.Stop();

            isRedirectingActive = false;
            this.toolStripButton2.Checked = false;
            this.toolStripButton2.Enabled = true;
            this.toolStripButton3.Enabled = false;
            this.toolStripButton1.Text = "Quét mạng";

            ClearPendingQueues();

            CArp oldArp = this.cArp;
            if (oldArp != null)
            {
                oldArp.DiscoveryFinished -= CArp_DiscoveryFinished;
                if (!unspoof)
                {
                    oldArp.stopArpDiscovery();
                    oldArp.stopRedirector();
                    oldArp.stopArpListener();
                }
                else
                {
                    oldArp.Dispose();
                }
                this.cArp = null;
            }

            PcList oldPcs = this.pcs;
            if (oldPcs != null)
            {
                oldPcs.Dispose();
                this.pcs = null;
            }
        }

        private void ResetGridToEmpty()
        {
            isUpdatingUi = true;
            try
            {
                this.treeGridView1.SuspendLayout();
                ipToNodeMap.Clear();
                if (this.treeGridView1.Nodes.Count > 0)
                {
                    this.treeGridView1.Nodes[0].Nodes.Clear();
                    this.treeGridView1.Nodes[0].Tag = null;
                    this.treeGridView1.Nodes[0].Cells[0].Value = "Gateway / Modem";
                    this.treeGridView1.Nodes[0].Cells[1].Value = string.Empty;
                    this.treeGridView1.Nodes[0].Cells[2].Value = string.Empty;
                    this.treeGridView1.Nodes[0].Cells[3].Value = string.Empty;
                    this.treeGridView1.Nodes[0].Cells[4].Value = string.Empty;
                    this.treeGridView1.Nodes[0].Cells[5].Value = 0;
                    this.treeGridView1.Nodes[0].Cells[6].Value = 0;
                    this.treeGridView1.Nodes[0].Cells[5].ReadOnly = true;
                    this.treeGridView1.Nodes[0].Cells[6].ReadOnly = true;
                    this.treeGridView1.Nodes[0].Cells[7].ReadOnly = true;
                    this.treeGridView1.Nodes[0].Cells[8].ReadOnly = true;
                }
            }
            finally
            {
                this.treeGridView1.ResumeLayout();
                isUpdatingUi = false;
            }
        }

        private int ParseMaxLimit()
        {
            if (txtLimit == null || string.IsNullOrEmpty(txtLimit.Text))
            {
                return 0;
            }
            int limit;
            if (int.TryParse(txtLimit.Text.Trim(), out limit) && limit > 0)
            {
                return limit;
            }
            return 0;
        }

        public void NicIsSelected(NetworkInterface nic)
        {
            if (nic == null)
            {
                return;
            }

            StopActiveSession(true);
            ResetGridToEmpty();

            this.pcs = new PcList();
            this.pcs.MaxClients = ParseMaxLimit();
            this.pcs.SetCallBackOnNewPC(new delegateOnNewPC(this.callbackOnNewPC));
            this.pcs.SetCallBackOnPCRemove(new delegateOnNewPC(this.callbackOnPCRemove));
            this.nicNet = nic;

            CArp carp = new CArp(nic, this.pcs);
            carp.DiscoveryFinished += CArp_DiscoveryFinished;
            this.cArp = carp;

            int listenerRes = carp.startArpListener();
            if (listenerRes != 0)
            {
                MessageBox.Show("Không thể mở card mạng đã chọn (mã lỗi " + listenerRes + "). Hãy kiểm tra Npcap/WinPcap và quyền Administrator.",
                    "Lỗi card mạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.cArp.findMacRouter();

            PC localPc = new PC();
            localPc.ip = new IPAddress(this.cArp.localIP);
            localPc.mac = new PhysicalAddress(this.cArp.localMAC);
            localPc.capDown = 0;
            localPc.capUp = 0;
            localPc.isLocalPc = true;
            localPc.name = "Your PC";
            localPc.nbPacketReceivedSinceLastReset = 0;
            localPc.nbPacketSentSinceLastReset = 0;
            localPc.redirect = true;
            localPc.timeSinceLastRarp = DateTime.Now;
            localPc.totalPacketReceived = 0;
            localPc.totalPacketSent = 0;
            localPc.isGateway = false;
            this.pcs.addPcToList(localPc);

            this.timer2.Interval = 5000;
            this.timer2.Start();
            this.timerUiFlush.Interval = 150;
            this.timerUiFlush.Start();

            if (this.treeGridView1.Nodes.Count > 0)
            {
                this.treeGridView1.Nodes[0].Expand();
            }

            this.lblAdapterName.Text = "Card mạng: " + nic.Description;
            this.lblStatus.Text = "Đã kết nối card mạng - Nhấn [Quét mạng] để tải danh sách thiết bị";
            UpdateDeviceCountLabel();
        }

        private void CArp_DiscoveryFinished(object sender, EventArgs e)
        {
            if (this.IsDisposed || !this.IsHandleCreated)
            {
                return;
            }
            try
            {
                this.BeginInvoke((MethodInvoker)delegate
                {
                    if (this.IsDisposed) return;
                    this.toolStripButton1.Text = "Quét mạng";
                    if (isRedirectingActive)
                    {
                        this.lblStatus.Text = "Đang kiểm soát mạng (ARP Spoofing đang chạy)";
                    }
                    else
                    {
                        this.lblStatus.Text = "Quét mạng hoàn tất - Chọn thiết bị cần chặn rồi nhấn [Bắt đầu]";
                    }
                });
            }
            catch { }
        }

        // Called on background arpListener thread (NEVER blocks UI thread!)
        private void callbackOnNewPC(PC pc)
        {
            if (pc == null || this.IsDisposed)
            {
                return;
            }
            lock (uiQueueLock)
            {
                pendingAddQueue.Enqueue(pc);
            }
            if (!pc.isLocalPc)
            {
                EnqueueDnsLookup(pc);
            }
        }

        private void callbackOnPCRemove(PC pc)
        {
            if (pc == null || this.IsDisposed)
            {
                return;
            }
            lock (uiQueueLock)
            {
                pendingRemoveQueue.Enqueue(pc);
            }
        }

        private void EnqueueDnsLookup(PC pc)
        {
            int gen = sessionGeneration;
            bool shouldSpawnWorker = false;
            lock (dnsQueueLock)
            {
                dnsQueue.Enqueue(pc);
                if (activeDnsWorkers < MaxConcurrentDnsWorkers)
                {
                    activeDnsWorkers++;
                    shouldSpawnWorker = true;
                }
            }
            if (shouldSpawnWorker)
            {
                ThreadPool.QueueUserWorkItem(DnsWorkerLoop, gen);
            }
        }

        private void DnsWorkerLoop(object state)
        {
            int startGen = (int)state;
            try
            {
                while (!this.IsDisposed && startGen == sessionGeneration)
                {
                    PC target = null;
                    lock (dnsQueueLock)
                    {
                        if (dnsQueue.Count > 0)
                        {
                            target = dnsQueue.Dequeue();
                        }
                        else
                        {
                            break;
                        }
                    }

                    if (target == null || target.ip == null)
                    {
                        continue;
                    }

                    string hostName = target.isGateway ? "Gateway / Router" : target.ip.ToString();
                    try
                    {
                        IPHostEntry entry = Dns.GetHostEntry(target.ip);
                        if (entry != null && !string.IsNullOrEmpty(entry.HostName))
                        {
                            hostName = entry.HostName;
                        }
                    }
                    catch
                    {
                        // Reverse DNS unavailable for this device - keep IP/default label
                    }

                    if (startGen == sessionGeneration && !this.IsDisposed)
                    {
                        target.name = hostName;
                        lock (uiQueueLock)
                        {
                            pendingNameQueue.Enqueue(new KeyValuePair<PC, string>(target, hostName));
                        }
                    }
                }
            }
            finally
            {
                lock (dnsQueueLock)
                {
                    if (activeDnsWorkers > 0)
                    {
                        activeDnsWorkers--;
                    }
                }
            }
        }

        // Batched UI flush timer (150ms): keeps UI 100% responsive even with hundreds of devices
        private void TimerUiFlush_Tick(object sender, EventArgs e)
        {
            if (this.IsDisposed || this.treeGridView1.Nodes.Count == 0)
            {
                return;
            }

            List<PC> toAdd = null;
            List<PC> toRemove = null;
            List<KeyValuePair<PC, string>> toRename = null;

            lock (uiQueueLock)
            {
                if (pendingAddQueue.Count > 0)
                {
                    int count = Math.Min(pendingAddQueue.Count, MaxAddsPerUiTick);
                    toAdd = new List<PC>(count);
                    for (int i = 0; i < count; i++)
                    {
                        toAdd.Add(pendingAddQueue.Dequeue());
                    }
                }
                if (pendingRemoveQueue.Count > 0)
                {
                    toRemove = new List<PC>(pendingRemoveQueue.Count);
                    while (pendingRemoveQueue.Count > 0)
                    {
                        toRemove.Add(pendingRemoveQueue.Dequeue());
                    }
                }
                if (pendingNameQueue.Count > 0)
                {
                    toRename = new List<KeyValuePair<PC, string>>(pendingNameQueue.Count);
                    while (pendingNameQueue.Count > 0)
                    {
                        toRename.Add(pendingNameQueue.Dequeue());
                    }
                }
            }

            if (toAdd == null && toRemove == null && toRename == null)
            {
                return;
            }

            isUpdatingUi = true;
            this.treeGridView1.SuspendLayout();
            try
            {
                if (toAdd != null)
                {
                    for (int i = 0; i < toAdd.Count; i++)
                    {
                        AddPcToGrid(toAdd[i]);
                    }
                }
                if (toRemove != null)
                {
                    for (int i = 0; i < toRemove.Count; i++)
                    {
                        RemovePcFromGrid(toRemove[i]);
                    }
                }
                if (toRename != null)
                {
                    for (int i = 0; i < toRename.Count; i++)
                    {
                        UpdatePcNameOnGrid(toRename[i].Key, toRename[i].Value);
                    }
                }
            }
            finally
            {
                this.treeGridView1.ResumeLayout();
                isUpdatingUi = false;
            }

            UpdateDeviceCountLabel();
        }

        private void AddPcToGrid(PC pc)
        {
            if (pc == null || pc.ip == null || this.treeGridView1.Nodes.Count == 0)
            {
                return;
            }

            string ipStr = pc.ip.ToString();
            string macStr = pc.mac != null ? pc.mac.ToString() : string.Empty;

            if (pc.isGateway)
            {
                TreeGridNode root = this.treeGridView1.Nodes[0];
                root.Tag = pc;
                root.Cells[0].Value = string.IsNullOrEmpty(pc.name) ? "Gateway / Modem" : pc.name;
                root.Cells[1].Value = ipStr;
                root.Cells[2].Value = macStr;
                root.Cells[5].Value = 0;
                root.Cells[6].Value = 0;
                root.Cells[5].ReadOnly = true;
                root.Cells[6].ReadOnly = true;
                root.Cells[7].ReadOnly = true;
                root.Cells[8].ReadOnly = true;
                root.ImageIndex = 1;
                return;
            }

            if (ipToNodeMap.ContainsKey(ipStr))
            {
                return;
            }

            int maxLimit = ParseMaxLimit();
            if (maxLimit > 0 && !pc.isLocalPc)
            {
                int clientCount = CountClientNodes();
                if (clientCount >= maxLimit)
                {
                    return;
                }
            }

            if (pc.isLocalPc)
            {
                TreeGridNode node = this.treeGridView1.Nodes[0].Nodes.Add("Your PC", ipStr, macStr, "0.0", "0.0", 0, 0, false, false);
                node.Tag = pc;
                node.ImageIndex = 0;
                node.Height = 26;
                node.Cells[5].ReadOnly = true;
                node.Cells[6].ReadOnly = true;
                node.Cells[7].ReadOnly = true;
                node.Cells[8].ReadOnly = true;
                ipToNodeMap[ipStr] = node;
            }
            else
            {
                string displayName = string.IsNullOrEmpty(pc.name) ? "Thiết bị (" + ipStr + ")" : pc.name;
                TreeGridNode node = this.treeGridView1.Nodes[0].Nodes.Add(displayName, ipStr, macStr, "0.0", "0.0", 0, 0, false, true);
                node.Tag = pc;
                node.ImageIndex = 0;
                node.Height = 26;
                node.Cells[5].ReadOnly = false;
                node.Cells[6].ReadOnly = false;
                ipToNodeMap[ipStr] = node;
            }
        }

        private void RemovePcFromGrid(PC pc)
        {
            if (pc == null || pc.ip == null || this.treeGridView1.Nodes.Count == 0)
            {
                return;
            }
            string ipStr = pc.ip.ToString();
            TreeGridNode node;
            if (ipToNodeMap.TryGetValue(ipStr, out node))
            {
                ipToNodeMap.Remove(ipStr);
                try
                {
                    this.treeGridView1.Nodes[0].Nodes.Remove(node);
                }
                catch { }
            }
        }

        private void UpdatePcNameOnGrid(PC pc, string hostName)
        {
            if (pc == null || pc.ip == null || this.treeGridView1.Nodes.Count == 0)
            {
                return;
            }
            if (pc.isGateway)
            {
                this.treeGridView1.Nodes[0].Cells[0].Value = hostName;
                this.treeGridView1.Nodes[0].ImageIndex = 1;
                return;
            }
            TreeGridNode node;
            if (ipToNodeMap.TryGetValue(pc.ip.ToString(), out node))
            {
                node.Cells[0].Value = hostName;
            }
        }

        private int CountClientNodes()
        {
            int count = 0;
            if (this.treeGridView1.Nodes.Count == 0) return 0;
            TreeGridNodeCollection children = this.treeGridView1.Nodes[0].Nodes;
            for (int i = 0; i < children.Count; i++)
            {
                PC nodePc = children[i].Tag as PC;
                if (nodePc != null && !nodePc.isLocalPc && !nodePc.isGateway)
                {
                    count++;
                }
            }
            return count;
        }

        private void UpdateDeviceCountLabel()
        {
            int totalClients = 0;
            int blockedClients = 0;
            if (this.treeGridView1.Nodes.Count > 0)
            {
                TreeGridNodeCollection children = this.treeGridView1.Nodes[0].Nodes;
                for (int i = 0; i < children.Count; i++)
                {
                    PC nodePc = children[i].Tag as PC;
                    if (nodePc != null && !nodePc.isLocalPc && !nodePc.isGateway)
                    {
                        totalClients++;
                        if (!nodePc.redirect)
                        {
                            blockedClients++;
                        }
                    }
                }
            }
            this.lblDeviceCount.Text = "Thiết bị: " + totalClients + " | Đang chặn: " + blockedClients;
        }

        // Toolbar 1: Quét mạng / Dừng quét
        private void ToolStripButton1_Click(object sender, EventArgs e)
        {
            if (this.cArp == null)
            {
                MessageBox.Show("Vui lòng chọn card mạng trước!", "Chưa chọn card mạng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (this.cArp.IsDiscovering)
            {
                this.cArp.stopArpDiscovery();
                this.toolStripButton1.Text = "Quét mạng";
                this.lblStatus.Text = "Đã dừng quét mạng";
                return;
            }

            if (this.pcs != null)
            {
                this.pcs.MaxClients = ParseMaxLimit();
            }

            int res = this.cArp.startArpDiscovery();
            if (res == 0)
            {
                this.toolStripButton1.Text = "Dừng quét";
                this.lblStatus.Text = "Đang quét các thiết bị trong mạng Wi-Fi...";
            }
            else
            {
                MessageBox.Show("Không thể bắt đầu quét mạng. Vui lòng kiểm tra lại card mạng.",
                    "Lỗi quét mạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Toolbar 2: Bắt đầu kiểm soát (Start Redirecting & ARP Spoofing)
        private void ToolStripButton2_Click(object sender, EventArgs e)
        {
            if (isRedirectingActive)
            {
                return;
            }

            if (this.cArp == null)
            {
                MessageBox.Show("Vui lòng chọn card mạng trước!", "Chưa chọn card mạng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int res = this.cArp.startRedirector();
            if (res == -3)
            {
                this.cArp.findMacRouter();
                MessageBox.Show("Chưa tìm thấy địa chỉ MAC của Modem/Router. Vui lòng nhấn [Quét mạng] trước rồi thử lại!",
                    "Chưa tìm thấy Modem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (res != 0)
            {
                MessageBox.Show("Không thể khởi động bộ điều hướng gói tin (mã lỗi " + res + ").",
                    "Lỗi khởi động", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            isRedirectingActive = true;
            this.toolStripButton2.Checked = true;
            this.toolStripButton2.Enabled = false;
            this.toolStripButton3.Enabled = true;

            this.timer1.Interval = 1000;
            this.timer1.Start();
            this.timerSpoof.Interval = 3000;
            this.timerSpoof.Start();

            // Trigger an immediate spoof pass in background so blocking takes effect right away
            TimerSpoof_Tick(this, EventArgs.Empty);

            this.lblStatus.Text = "Đang kiểm soát mạng (ARP Spoofing đang chạy)";
        }

        // Toolbar 3: Dừng kiểm soát (giữ nguyên danh sách thiết bị, khôi phục internet)
        private void ToolStripButton3_Click(object sender, EventArgs e)
        {
            if (!isRedirectingActive)
            {
                return;
            }

            this.timer1.Stop();
            this.timerSpoof.Stop();
            isRedirectingActive = false;
            this.toolStripButton2.Checked = false;
            this.toolStripButton2.Enabled = true;
            this.toolStripButton3.Enabled = false;

            CArp arpRef = this.cArp;
            if (arpRef != null)
            {
                this.lblStatus.Text = "Đang dừng kiểm soát và khôi phục mạng cho các thiết bị...";
                ThreadPool.QueueUserWorkItem(delegate
                {
                    arpRef.stopRedirector();
                    arpRef.completeUnspoof();
                    if (!this.IsDisposed && this.IsHandleCreated)
                    {
                        try
                        {
                            this.BeginInvoke((MethodInvoker)delegate
                            {
                                if (!this.IsDisposed && !isRedirectingActive)
                                {
                                    this.lblStatus.Text = "Đã dừng kiểm soát - Kết nối mạng đã được khôi phục";
                                }
                            });
                        }
                        catch { }
                    }
                });
            }
        }

        // Toolbar 4: Chặn tất cả
        private void toolStripButton4_Click_1(object sender, EventArgs e)
        {
            SetBlockAllClients(true);
        }

        // Toolbar 5: Bỏ chặn tất cả
        private void BtnUnblockAll_Click(object sender, EventArgs e)
        {
            SetBlockAllClients(false);
        }

        private void SetBlockAllClients(bool block)
        {
            this.treeGridView1.EndEdit();
            if (this.treeGridView1.Nodes.Count == 0 || this.treeGridView1.Nodes[0].Nodes.Count == 0)
            {
                MessageBox.Show("Chưa có danh sách thiết bị. Vui lòng nhấn [Quét mạng] trước!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            isUpdatingUi = true;
            this.treeGridView1.SuspendLayout();
            try
            {
                TreeGridNodeCollection children = this.treeGridView1.Nodes[0].Nodes;
                for (int i = 0; i < children.Count; i++)
                {
                    TreeGridNode pcNode = children[i];
                    PC pcFromNode = pcNode.Tag as PC;
                    if (pcFromNode == null || pcFromNode.isLocalPc || pcFromNode.isGateway)
                    {
                        pcNode.Cells[7].Value = false;
                        continue;
                    }

                    pcNode.Cells[7].Value = block;
                    lock (pcFromNode)
                    {
                        pcFromNode.redirect = !block;
                    }
                }
            }
            finally
            {
                this.treeGridView1.ResumeLayout();
                isUpdatingUi = false;
            }

            UpdateDeviceCountLabel();

            if (block && !isRedirectingActive)
            {
                this.lblStatus.Text = "Đã tích chặn tất cả - Nhấn [Bắt đầu] để áp dụng chặn mạng!";
            }
        }

        // Toolbar 6: Làm mới hoàn toàn danh sách
        private void BtnReset_Click(object sender, EventArgs e)
        {
            this.treeGridView1.EndEdit();
            if (this.nicNet != null)
            {
                this.NicIsSelected(this.nicNet);
                this.lblStatus.Text = "Đã làm mới danh sách - Nhấn [Quét mạng] để quét lại";
            }
        }

        // Toolbar 7: Đổi card mạng
        private void BtnAdapter_Click(object sender, EventArgs e)
        {
            StopActiveSession(true);
            ResetGridToEmpty();
            this.lblAdapterName.Text = "Card mạng: Chưa chọn";
            this.lblStatus.Text = "Đang chọn card mạng...";
            UpdateDeviceCountLabel();

            CAdapter cadapter = new CAdapter();
            this.cAdapter = cadapter;
            cadapter.Show((IWin32Window)this);
        }

        // Toolbar 8: Giới hạn số thiết bị
        private void TxtLimit_TextChanged(object sender, EventArgs e)
        {
            int limit = ParseMaxLimit();
            this.currentLimit = limit;
            if (this.pcs != null)
            {
                this.pcs.MaxClients = limit;
            }
        }

        private void TreeGridView1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (this.treeGridView1.IsCurrentCellDirty &&
                this.treeGridView1.CurrentCell != null &&
                (this.treeGridView1.CurrentCell.ColumnIndex == 7 || this.treeGridView1.CurrentCell.ColumnIndex == 8))
            {
                this.treeGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void TreeGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (isUpdatingUi || e.RowIndex < 1 || this.pcs == null)
            {
                return;
            }
            if (e.ColumnIndex < 5 || e.ColumnIndex > 8)
            {
                return;
            }

            try
            {
                DataGridViewRow row = this.treeGridView1.Rows[e.RowIndex];
                TreeGridNode node = row as TreeGridNode;
                PC pcFromRow = node != null ? node.Tag as PC : null;

                if (pcFromRow == null && row.Cells[1].Value != null)
                {
                    IPAddress parsedIp;
                    if (IPAddress.TryParse(row.Cells[1].Value.ToString(), out parsedIp))
                    {
                        pcFromRow = this.pcs.getPCFromIP(parsedIp.GetAddressBytes());
                    }
                }

                if (pcFromRow == null || pcFromRow.isGateway || pcFromRow.isLocalPc)
                {
                    return;
                }

                if (e.ColumnIndex == 5)
                {
                    int capVal = Convert.ToInt32(row.Cells[5].Value);
                    if (capVal < 0) capVal = 0;
                    lock (pcFromRow)
                    {
                        pcFromRow.capDown = capVal * 1024;
                    }
                }
                else if (e.ColumnIndex == 6)
                {
                    int capVal = Convert.ToInt32(row.Cells[6].Value);
                    if (capVal < 0) capVal = 0;
                    lock (pcFromRow)
                    {
                        pcFromRow.capUp = capVal * 1024;
                    }
                }
                else if (e.ColumnIndex == 7)
                {
                    bool isBlocked = row.Cells[7].Value != null && Convert.ToBoolean(row.Cells[7].Value);
                    lock (pcFromRow)
                    {
                        pcFromRow.redirect = !isBlocked;
                    }
                    UpdateDeviceCountLabel();
                    if (isBlocked && !isRedirectingActive)
                    {
                        this.lblStatus.Text = "Đã chọn chặn thiết bị - Nhấn [Bắt đầu] để áp dụng!";
                    }
                }
                else if (e.ColumnIndex == 8)
                {
                    bool isSpoofed = row.Cells[8].Value != null && Convert.ToBoolean(row.Cells[8].Value);
                    if (!isSpoofed && this.cArp != null && this.cArp.routerIP != null)
                    {
                        CArp arpRef = this.cArp;
                        IPAddress targetIp = pcFromRow.ip;
                        IPAddress gwIp = new IPAddress(arpRef.routerIP);
                        ThreadPool.QueueUserWorkItem(delegate
                        {
                            for (int i = 0; i < 10; i++)
                            {
                                arpRef.UnSpoof(targetIp, gwIp);
                                Thread.Sleep(15);
                            }
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("[CellValueChanged] " + ex.Message);
            }
        }

        private unsafe void ArpForm_Load(object sender, EventArgs e)
        {
            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                null,
                this.treeGridView1,
                new object[] { true });

            try
            {
                System.Drawing.Icon exeIcon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (exeIcon != null)
                {
                    this.Icon = exeIcon;
                    this.SelfishNetTrayIcon.Icon = exeIcon;
                }
            }
            catch { }

            if (args.Length > 1 && args[1] == "minimize")
            {
                first_start = true;
                minimized = true;
            }

            if ((IntPtr)this.driver.openDeviceDriver((sbyte*)(void*)Marshal.StringToHGlobalAnsi("npcap")) == IntPtr.Zero)
            {
                if (System.IO.File.Exists("license.txt"))
                {
                    CWizard cwizard = new CWizard();
                    cwizard.Show((IWin32Window)this);
                    Decoder decoder = Encoding.UTF7.GetDecoder();
                    using (FileStream fileStream = System.IO.File.OpenRead("license.txt"))
                    {
                        byte[] numArray = new byte[(int)fileStream.Length];
                        fileStream.Read(numArray, 0, (int)fileStream.Length);
                        char[] chars = new char[decoder.GetCharCount(numArray, 0, numArray.Length)];
                        decoder.GetChars(numArray, 0, numArray.Length, chars, 0);
                        cwizard.richTextBox1.Text = new string(chars);
                    }
                }
                else
                {
                    this.licenseAccepted();
                }
            }
            else
            {
                MessageBox.Show("Driver WinPcap already installed");
            }
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (this.pcs == null || this.treeGridView1.Nodes.Count == 0)
            {
                return;
            }

            ++this.timerStatCount;
            float intervalSec = (float)this.timer1.Interval / 1000f;
            float divisor = intervalSec * (float)this.timerStatCount;
            if (divisor <= 0f) divisor = 1f;

            isUpdatingUi = true;
            this.treeGridView1.SuspendLayout();
            try
            {
                TreeGridNodeCollection children = this.treeGridView1.Nodes[0].Nodes;
                for (int i = 0; i < children.Count; ++i)
                {
                    TreeGridNode node = children[i];
                    PC pcFromNode = node.Tag as PC;
                    if (pcFromNode != null)
                    {
                        float downKbps = (float)pcFromNode.nbPacketReceivedSinceLastReset * 0.0009765625f / divisor;
                        float upKbps = (float)pcFromNode.nbPacketSentSinceLastReset * 0.0009765625f / divisor;

                        string downText = downKbps.ToString("0.0");
                        string upText = upKbps.ToString("0.0");

                        if (node.Cells[3].Value == null || node.Cells[3].Value.ToString() != downText)
                        {
                            node.Cells[3].Value = downText;
                        }
                        if (node.Cells[4].Value == null || node.Cells[4].Value.ToString() != upText)
                        {
                            node.Cells[4].Value = upText;
                        }
                    }
                }
            }
            finally
            {
                this.treeGridView1.ResumeLayout();
                isUpdatingUi = false;
            }

            this.pcs.ResetAllPacketsCount();
            this.timerStatCount = 0;
        }

        private void Timer2_Tick(object sender, EventArgs e)
        {
            if (this.pcs == null || this.cArp == null || this.treeGridView1.Nodes.Count == 0)
            {
                return;
            }

            List<PC> toRemove = null;
            List<string> toPing = null;
            long nowTicks = DateTime.Now.Ticks;

            TreeGridNodeCollection children = this.treeGridView1.Nodes[0].Nodes;
            for (int i = children.Count - 1; i >= 0; i--)
            {
                PC pcFromNode = children[i].Tag as PC;
                if (pcFromNode != null && pcFromNode.timeSinceLastRarp != null)
                {
                    long timeDiff = nowTicks - ((DateTime)pcFromNode.timeSinceLastRarp).Ticks;
                    if (!pcFromNode.isGateway && !pcFromNode.isLocalPc && timeDiff > 3500000000L)
                    {
                        if (toRemove == null) toRemove = new List<PC>();
                        toRemove.Add(pcFromNode);
                    }
                    else if (!pcFromNode.isLocalPc && timeDiff > 200000000L)
                    {
                        if (toPing == null) toPing = new List<string>();
                        toPing.Add(pcFromNode.ip.ToString());
                    }
                }
            }

            if (toRemove != null)
            {
                for (int i = 0; i < toRemove.Count; i++)
                {
                    this.pcs.removePcFromList(toRemove[i]);
                }
            }

            // Send keep-alive ARP pings on background thread (never block UI)
            if (toPing != null && toPing.Count > 0 && Interlocked.CompareExchange(ref isPingSending, 1, 0) == 0)
            {
                CArp arpRef = this.cArp;
                int gen = sessionGeneration;
                ThreadPool.QueueUserWorkItem(delegate
                {
                    try
                    {
                        for (int i = 0; i < toPing.Count; i++)
                        {
                            if (gen != sessionGeneration || this.IsDisposed) break;
                            arpRef.findMac(toPing[i]);
                            Thread.Sleep(2);
                        }
                    }
                    finally
                    {
                        Interlocked.Exchange(ref isPingSending, 0);
                    }
                });
            }
        }

        private void TimerSpoof_Tick(object sender, EventArgs e)
        {
            if (!isRedirectingActive || this.cArp == null || this.cArp.routerIP == null || this.treeGridView1.Nodes.Count == 0)
            {
                return;
            }

            if (Interlocked.CompareExchange(ref isSpoofSending, 1, 0) != 0)
            {
                return; // Previous spoof pass still running
            }

            List<IPAddress> targets = new List<IPAddress>();
            TreeGridNodeCollection children = this.treeGridView1.Nodes[0].Nodes;
            for (int i = 0; i < children.Count; i++)
            {
                TreeGridNode node = children[i];
                if (node.Cells[8].Value != null && Convert.ToBoolean(node.Cells[8].Value))
                {
                    PC pcFromNode = node.Tag as PC;
                    if (pcFromNode != null && !pcFromNode.isLocalPc && !pcFromNode.isGateway)
                    {
                        targets.Add(pcFromNode.ip);
                    }
                }
            }

            if (targets.Count == 0)
            {
                Interlocked.Exchange(ref isSpoofSending, 0);
                return;
            }

            CArp arpRef = this.cArp;
            IPAddress gwIp = new IPAddress(arpRef.routerIP);
            int gen = sessionGeneration;

            // Send ARP spoof packets on background thread (prevents UI freeze with many devices)
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    for (int i = 0; i < targets.Count; i++)
                    {
                        if (!isRedirectingActive || gen != sessionGeneration || this.IsDisposed)
                        {
                            break;
                        }
                        arpRef.Spoof(targets[i], gwIp);
                        if (targets.Count > 30)
                        {
                            Thread.Sleep(1);
                        }
                    }
                }
                finally
                {
                    Interlocked.Exchange(ref isSpoofSending, 0);
                }
            });
        }

        private void ViewMenuIP_CheckStateChanged(object sender, EventArgs e)
        {
            this.ColPCIP.Visible = this.ViewMenuIP.Checked;
        }

        private void ViewMenuMAC_CheckStateChanged(object sender, EventArgs e)
        {
            this.ColPCMac.Visible = this.ViewMenuMAC.Checked;
        }

        private void ViewMenuDownload_CheckStateChanged(object sender, EventArgs e)
        {
            this.ColDownload.Visible = this.ViewMenuDownload.Checked;
        }

        private void ViewMenuUpload_CheckStateChanged(object sender, EventArgs e)
        {
            this.ColUpload.Visible = this.ViewMenuUpload.Checked;
        }

        private void ViewMenuDownloadCap_CheckStateChanged(object sender, EventArgs e)
        {
            this.ColDownCap.Visible = this.ViewMenuDownloadCap.Checked;
        }

        private void ViewMenuUploadCap_CheckStateChanged(object sender, EventArgs e)
        {
            this.ColUploadCap.Visible = this.ViewMenuUploadCap.Checked;
        }

        private void ViewMenuBlock_CheckStateChanged(object sender, EventArgs e)
        {
            this.ColBlock.Visible = this.ViewMenuBlock.Checked;
        }

        private void ViewMenuSpoof_CheckStateChanged(object sender, EventArgs e)
        {
            this.ColSpoof.Visible = this.ViewMenuSpoof.Checked;
        }

        private void SelfishNetTrayIcon_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Show();
            this.WindowState = FormWindowState.Normal;
        }

        private void ArpForm_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
            {
                Hide();
            }
            else if (first_start)
            {
                CAdapter cadapter = new CAdapter();
                this.cAdapter = cadapter;
                cadapter.Show((IWin32Window)this);
                first_start = false;
            }
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ShowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Show();
            this.WindowState = FormWindowState.Normal;
        }

        private void ArpForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!systemShutdown)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát ứng dụng? (Mạng của các máy đang bị chặn sẽ được khôi phục)",
                    "Xác nhận thoát", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result != DialogResult.OK)
                {
                    e.Cancel = true;
                    return;
                }
            }

            if (WindowState == FormWindowState.Minimized)
            {
                Show();
            }

            StopActiveSession(true);
            SelfishNetTrayIcon.Visible = false;
            SelfishNetTrayIcon.Dispose();
            Environment.Exit(0);
        }

        private void ArpForm_Shown(object sender, EventArgs e)
        {
            if (args.Length > 1 && args[1] == "minimize")
            {
                minimized = true;
                this.WindowState = FormWindowState.Minimized;
            }
            Opacity = 100;
        }

        private static int WM_QUERYENDSESSION = 0x11;
        public static bool systemShutdown = false;

        protected override void WndProc(ref System.Windows.Forms.Message m)
        {
            if (m.Msg == WM_QUERYENDSESSION)
            {
                systemShutdown = true;
            }
            base.WndProc(ref m);
        }

        private void treeGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

#pragma warning restore  // Falta el comentario XML para el tipo o miembro visible públicamente
    }
}