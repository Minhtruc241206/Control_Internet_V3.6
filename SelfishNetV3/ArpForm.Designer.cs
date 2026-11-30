using AdvancedDataGridView;

namespace SelfishNetv3
{
    partial class ArpForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            AdvancedDataGridView.TreeGridNode treeGridNode1 = new AdvancedDataGridView.TreeGridNode();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ArpForm));
            this.treeGridView1 = new AdvancedDataGridView.TreeGridView();
            this.ColPCName = new AdvancedDataGridView.TreeGridColumn();
            this.ColPCIP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPCMac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDownload = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColUpload = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDownCap = new DataGridViewNumericUpDownElements.DataGridViewNumericUpDownColumn();
            this.ColUploadCap = new DataGridViewNumericUpDownElements.DataGridViewNumericUpDownColumn();
            this.ColBlock = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColSpoof = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ContextMenuViews = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ViewMenuIP = new System.Windows.Forms.ToolStripMenuItem();
            this.ViewMenuMAC = new System.Windows.Forms.ToolStripMenuItem();
            this.ViewMenuDownload = new System.Windows.Forms.ToolStripMenuItem();
            this.ViewMenuUpload = new System.Windows.Forms.ToolStripMenuItem();
            this.ViewMenuDownloadCap = new System.Windows.Forms.ToolStripMenuItem();
            this.ViewMenuUploadCap = new System.Windows.Forms.ToolStripMenuItem();
            this.ViewMenuBlock = new System.Windows.Forms.ToolStripMenuItem();
            this.ViewMenuSpoof = new System.Windows.Forms.ToolStripMenuItem();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.timerSpoof = new System.Windows.Forms.Timer(this.components);
            this.timerUiFlush = new System.Windows.Forms.Timer(this.components);
            this.SelfishNetTrayIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.SelfishNetTray = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.btnUnblockAll = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.btnReset = new System.Windows.Forms.ToolStripButton();
            this.btnAdapter = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.lblLimit = new System.Windows.Forms.ToolStripLabel();
            this.txtLimit = new System.Windows.Forms.ToolStripTextBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblDeviceCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblAdapterName = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.treeGridView1)).BeginInit();
            this.ContextMenuViews.SuspendLayout();
            this.SelfishNetTray.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // treeGridView1
            // 
            this.treeGridView1.AllowUserToAddRows = false;
            this.treeGridView1.AllowUserToDeleteRows = false;
            this.treeGridView1.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.treeGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.treeGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.treeGridView1.BackgroundColor = System.Drawing.SystemColors.Window;
            this.treeGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.treeGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.treeGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            this.treeGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.treeGridView1.ColumnHeadersHeight = 32;
            this.treeGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.treeGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColPCName,
            this.ColPCIP,
            this.ColPCMac,
            this.ColDownload,
            this.ColUpload,
            this.ColDownCap,
            this.ColUploadCap,
            this.ColBlock,
            this.ColSpoof});
            this.treeGridView1.ContextMenuStrip = this.ContextMenuViews;
            this.treeGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeGridView1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.treeGridView1.EnableHeadersVisualStyles = false;
            this.treeGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.treeGridView1.ImageList = this.imageList1;
            this.treeGridView1.Location = new System.Drawing.Point(0, 34);
            this.treeGridView1.Name = "treeGridView1";
            treeGridNode1.Height = 26;
            treeGridNode1.ImageIndex = 1;
            this.treeGridView1.Nodes.Add(treeGridNode1);
            this.treeGridView1.RowHeadersVisible = false;
            this.treeGridView1.RowHeadersWidth = 51;
            this.treeGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.treeGridView1.ShowCellErrors = false;
            this.treeGridView1.ShowCellToolTips = false;
            this.treeGridView1.ShowEditingIcon = false;
            this.treeGridView1.ShowRowErrors = false;
            this.treeGridView1.Size = new System.Drawing.Size(1024, 490);
            this.treeGridView1.TabIndex = 1;
            this.treeGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.treeGridView1_CellContentClick);
            this.treeGridView1.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.TreeGridView1_CellValueChanged);
            this.treeGridView1.CurrentCellDirtyStateChanged += new System.EventHandler(this.TreeGridView1_CurrentCellDirtyStateChanged);
            // 
            // ColPCName
            // 
            this.ColPCName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColPCName.DefaultNodeImage = null;
            this.ColPCName.FillWeight = 180F;
            this.ColPCName.HeaderText = "Tên thiết bị";
            this.ColPCName.MinimumWidth = 100;
            this.ColPCName.Name = "ColPCName";
            this.ColPCName.ReadOnly = true;
            this.ColPCName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColPCIP
            // 
            this.ColPCIP.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColPCIP.FillWeight = 110F;
            this.ColPCIP.HeaderText = "Địa chỉ IP";
            this.ColPCIP.MinimumWidth = 90;
            this.ColPCIP.Name = "ColPCIP";
            this.ColPCIP.ReadOnly = true;
            this.ColPCIP.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColPCMac
            // 
            this.ColPCMac.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColPCMac.FillWeight = 120F;
            this.ColPCMac.HeaderText = "Địa chỉ MAC";
            this.ColPCMac.MinimumWidth = 100;
            this.ColPCMac.Name = "ColPCMac";
            this.ColPCMac.ReadOnly = true;
            this.ColPCMac.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColDownload
            // 
            this.ColDownload.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColDownload.FillWeight = 85F;
            this.ColDownload.HeaderText = "Download (KB/s)";
            this.ColDownload.MinimumWidth = 65;
            this.ColDownload.Name = "ColDownload";
            this.ColDownload.ReadOnly = true;
            this.ColDownload.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColUpload
            // 
            this.ColUpload.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColUpload.FillWeight = 85F;
            this.ColUpload.HeaderText = "Upload (KB/s)";
            this.ColUpload.MinimumWidth = 65;
            this.ColUpload.Name = "ColUpload";
            this.ColUpload.ReadOnly = true;
            this.ColUpload.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColDownCap
            // 
            this.ColDownCap.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColDownCap.FillWeight = 85F;
            this.ColDownCap.HeaderText = "Giới hạn Down";
            this.ColDownCap.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.ColDownCap.MinimumWidth = 65;
            this.ColDownCap.Name = "ColDownCap";
            this.ColDownCap.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // ColUploadCap
            // 
            this.ColUploadCap.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColUploadCap.FillWeight = 85F;
            this.ColUploadCap.HeaderText = "Giới hạn Up";
            this.ColUploadCap.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.ColUploadCap.MinimumWidth = 65;
            this.ColUploadCap.Name = "ColUploadCap";
            this.ColUploadCap.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // ColBlock
            // 
            this.ColBlock.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColBlock.FillWeight = 60F;
            this.ColBlock.HeaderText = "Chặn";
            this.ColBlock.MinimumWidth = 50;
            this.ColBlock.Name = "ColBlock";
            // 
            // ColSpoof
            // 
            this.ColSpoof.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColSpoof.FillWeight = 60F;
            this.ColSpoof.HeaderText = "Spoof";
            this.ColSpoof.MinimumWidth = 50;
            this.ColSpoof.Name = "ColSpoof";
            this.ColSpoof.Visible = false;
            // 
            // ContextMenuViews
            // 
            this.ContextMenuViews.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ContextMenuViews.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ViewMenuIP,
            this.ViewMenuMAC,
            this.ViewMenuDownload,
            this.ViewMenuUpload,
            this.ViewMenuDownloadCap,
            this.ViewMenuUploadCap,
            this.ViewMenuBlock,
            this.ViewMenuSpoof});
            this.ContextMenuViews.Name = "ContextMenuViews";
            this.ContextMenuViews.Size = new System.Drawing.Size(207, 212);
            // 
            // ViewMenuIP
            // 
            this.ViewMenuIP.Checked = true;
            this.ViewMenuIP.CheckOnClick = true;
            this.ViewMenuIP.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ViewMenuIP.Name = "ViewMenuIP";
            this.ViewMenuIP.Size = new System.Drawing.Size(206, 26);
            this.ViewMenuIP.Text = "Địa chỉ IP";
            this.ViewMenuIP.CheckStateChanged += new System.EventHandler(this.ViewMenuIP_CheckStateChanged);
            // 
            // ViewMenuMAC
            // 
            this.ViewMenuMAC.Checked = true;
            this.ViewMenuMAC.CheckOnClick = true;
            this.ViewMenuMAC.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ViewMenuMAC.Name = "ViewMenuMAC";
            this.ViewMenuMAC.Size = new System.Drawing.Size(206, 26);
            this.ViewMenuMAC.Text = "Địa chỉ MAC";
            this.ViewMenuMAC.CheckStateChanged += new System.EventHandler(this.ViewMenuMAC_CheckStateChanged);
            // 
            // ViewMenuDownload
            // 
            this.ViewMenuDownload.Checked = true;
            this.ViewMenuDownload.CheckOnClick = true;
            this.ViewMenuDownload.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ViewMenuDownload.Name = "ViewMenuDownload";
            this.ViewMenuDownload.Size = new System.Drawing.Size(206, 26);
            this.ViewMenuDownload.Text = "Download (KB/s)";
            this.ViewMenuDownload.CheckStateChanged += new System.EventHandler(this.ViewMenuDownload_CheckStateChanged);
            // 
            // ViewMenuUpload
            // 
            this.ViewMenuUpload.Checked = true;
            this.ViewMenuUpload.CheckOnClick = true;
            this.ViewMenuUpload.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ViewMenuUpload.Name = "ViewMenuUpload";
            this.ViewMenuUpload.Size = new System.Drawing.Size(206, 26);
            this.ViewMenuUpload.Text = "Upload (KB/s)";
            this.ViewMenuUpload.CheckStateChanged += new System.EventHandler(this.ViewMenuUpload_CheckStateChanged);
            // 
            // ViewMenuDownloadCap
            // 
            this.ViewMenuDownloadCap.Checked = true;
            this.ViewMenuDownloadCap.CheckOnClick = true;
            this.ViewMenuDownloadCap.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ViewMenuDownloadCap.Name = "ViewMenuDownloadCap";
            this.ViewMenuDownloadCap.Size = new System.Drawing.Size(206, 26);
            this.ViewMenuDownloadCap.Text = "Giới hạn Download";
            this.ViewMenuDownloadCap.CheckStateChanged += new System.EventHandler(this.ViewMenuDownloadCap_CheckStateChanged);
            // 
            // ViewMenuUploadCap
            // 
            this.ViewMenuUploadCap.Checked = true;
            this.ViewMenuUploadCap.CheckOnClick = true;
            this.ViewMenuUploadCap.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ViewMenuUploadCap.Name = "ViewMenuUploadCap";
            this.ViewMenuUploadCap.Size = new System.Drawing.Size(206, 26);
            this.ViewMenuUploadCap.Text = "Giới hạn Upload";
            this.ViewMenuUploadCap.CheckStateChanged += new System.EventHandler(this.ViewMenuUploadCap_CheckStateChanged);
            // 
            // ViewMenuBlock
            // 
            this.ViewMenuBlock.Checked = true;
            this.ViewMenuBlock.CheckOnClick = true;
            this.ViewMenuBlock.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ViewMenuBlock.Name = "ViewMenuBlock";
            this.ViewMenuBlock.Size = new System.Drawing.Size(206, 26);
            this.ViewMenuBlock.Text = "Chặn (Block)";
            this.ViewMenuBlock.CheckStateChanged += new System.EventHandler(this.ViewMenuBlock_CheckStateChanged);
            // 
            // ViewMenuSpoof
            // 
            this.ViewMenuSpoof.CheckOnClick = true;
            this.ViewMenuSpoof.Name = "ViewMenuSpoof";
            this.ViewMenuSpoof.Size = new System.Drawing.Size(206, 26);
            this.ViewMenuSpoof.Text = "Spoof";
            this.ViewMenuSpoof.CheckStateChanged += new System.EventHandler(this.ViewMenuSpoof_CheckStateChanged);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "toolStripButton1.Image.png");
            this.imageList1.Images.SetKeyName(1, "toolStripButton2.Image.png");
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // timer2
            // 
            this.timer2.Interval = 5000;
            this.timer2.Tick += new System.EventHandler(this.Timer2_Tick);
            // 
            // timerSpoof
            // 
            this.timerSpoof.Interval = 3000;
            this.timerSpoof.Tick += new System.EventHandler(this.TimerSpoof_Tick);
            // 
            // timerUiFlush
            // 
            this.timerUiFlush.Interval = 150;
            this.timerUiFlush.Tick += new System.EventHandler(this.TimerUiFlush_Tick);
            // 
            // SelfishNetTrayIcon
            // 
            this.SelfishNetTrayIcon.BalloonTipText = "SelfishNet đang chạy ẩn dưới khay hệ thống";
            this.SelfishNetTrayIcon.BalloonTipTitle = "SelfishNet";
            this.SelfishNetTrayIcon.ContextMenuStrip = this.SelfishNetTray;
            this.SelfishNetTrayIcon.Text = "SelfishNet v3";
            this.SelfishNetTrayIcon.Visible = true;
            this.SelfishNetTrayIcon.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.SelfishNetTrayIcon_MouseDoubleClick);
            // 
            // SelfishNetTray
            // 
            this.SelfishNetTray.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.SelfishNetTray.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.SelfishNetTray.Name = "SelfishNetTray";
            this.SelfishNetTray.Size = new System.Drawing.Size(152, 56);
            // 
            // showToolStripMenuItem
            // 
            this.showToolStripMenuItem.Image = global::SelfishNetv3.Properties.Resources._167;
            this.showToolStripMenuItem.Name = "showToolStripMenuItem";
            this.showToolStripMenuItem.Size = new System.Drawing.Size(151, 26);
            this.showToolStripMenuItem.Text = "Mở cửa sổ";
            this.showToolStripMenuItem.Click += new System.EventHandler(this.ShowToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Image = global::SelfishNetv3.Properties.Resources._172;
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(151, 26);
            this.exitToolStripMenuItem.Text = "Thoát";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.ExitToolStripMenuItem_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.AutoSize = false;
            this.toolStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.toolStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1,
            this.toolStripSeparator1,
            this.toolStripButton2,
            this.toolStripButton3,
            this.toolStripSeparator2,
            this.toolStripButton4,
            this.btnUnblockAll,
            this.toolStripSeparator3,
            this.btnReset,
            this.btnAdapter,
            this.toolStripSeparator4,
            this.lblLimit,
            this.txtLimit});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.toolStrip1.Size = new System.Drawing.Size(1024, 34);
            this.toolStrip1.Stretch = true;
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "Thanh công cụ";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Image = global::SelfishNetv3.Properties.Resources.Network_Map;
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Margin = new System.Windows.Forms.Padding(0, 1, 2, 1);
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(107, 28);
            this.toolStripButton1.Text = "Quét mạng";
            this.toolStripButton1.ToolTipText = "Quét danh sách các thiết bị đang kết nối cùng Wi-Fi / LAN";
            this.toolStripButton1.Click += new System.EventHandler(this.ToolStripButton1_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 30);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.Image = global::SelfishNetv3.Properties.Resources.Network_ConnectTo;
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(84, 28);
            this.toolStripButton2.Text = "Bắt đầu";
            this.toolStripButton2.ToolTipText = "Bắt đầu kiểm soát mạng (ARP Spoofing) để áp dụng chặn hoặc giới hạn tốc độ";
            this.toolStripButton2.Click += new System.EventHandler(this.ToolStripButton2_Click);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.Enabled = false;
            this.toolStripButton3.Image = global::SelfishNetv3.Properties.Resources.DisconnectedDrive;
            this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton3.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Size = new System.Drawing.Size(70, 28);
            this.toolStripButton3.Text = "Dừng";
            this.toolStripButton3.ToolTipText = "Dừng kiểm soát và khôi phục kết nối mạng cho tất cả thiết bị (giữ nguyên danh sác" +
    "h)";
            this.toolStripButton3.Click += new System.EventHandler(this.ToolStripButton3_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 30);
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton4.Image")));
            this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton4.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(107, 28);
            this.toolStripButton4.Text = "Chặn tất cả";
            this.toolStripButton4.ToolTipText = "Chặn internet toàn bộ thiết bị khác trong mạng (trừ máy của bạn và Modem)";
            this.toolStripButton4.Click += new System.EventHandler(this.toolStripButton4_Click_1);
            // 
            // btnUnblockAll
            // 
            this.btnUnblockAll.Image = global::SelfishNetv3.Properties.Resources._112_Plus_Orange_32x32_72;
            this.btnUnblockAll.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnUnblockAll.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnUnblockAll.Name = "btnUnblockAll";
            this.btnUnblockAll.Size = new System.Drawing.Size(127, 28);
            this.btnUnblockAll.Text = "Bỏ chặn tất cả";
            this.btnUnblockAll.ToolTipText = "Bỏ chặn internet cho toàn bộ thiết bị trong danh sách";
            this.btnUnblockAll.Click += new System.EventHandler(this.BtnUnblockAll_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 30);
            // 
            // btnReset
            // 
            this.btnReset.Image = global::SelfishNetv3.Properties.Resources._167;
            this.btnReset.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnReset.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(91, 28);
            this.btnReset.Text = "Làm mới";
            this.btnReset.ToolTipText = "Dừng kiểm soát, xóa danh sách cũ và khởi tạo lại để quét mới";
            this.btnReset.Click += new System.EventHandler(this.BtnReset_Click);
            // 
            // btnAdapter
            // 
            this.btnAdapter.Image = global::SelfishNetv3.Properties.Resources.toolStripButton1_Image;
            this.btnAdapter.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnAdapter.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnAdapter.Name = "btnAdapter";
            this.btnAdapter.Size = new System.Drawing.Size(99, 28);
            this.btnAdapter.Text = "Đổi mạng";
            this.btnAdapter.ToolTipText = "Chọn lại card mạng Wi-Fi / LAN";
            this.btnAdapter.Click += new System.EventHandler(this.BtnAdapter_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 30);
            // 
            // lblLimit
            // 
            this.lblLimit.Name = "lblLimit";
            this.lblLimit.Size = new System.Drawing.Size(99, 27);
            this.lblLimit.Text = "Giới hạn máy:";
            this.lblLimit.ToolTipText = "Nhập số thiết bị tối đa hiển thị (để trống hoặc 0 = không giới hạn)";
            // 
            // txtLimit
            // 
            this.txtLimit.AutoSize = false;
            this.txtLimit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLimit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtLimit.Name = "txtLimit";
            this.txtLimit.Size = new System.Drawing.Size(55, 27);
            this.txtLimit.ToolTipText = "Nhập số thiết bị tối đa (để trống hoặc 0 = không giới hạn)";
            this.txtLimit.TextChanged += new System.EventHandler(this.TxtLimit_TextChanged);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblDeviceCount,
            this.lblAdapterName});
            this.statusStrip1.Location = new System.Drawing.Point(0, 524);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1024, 30);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(642, 24);
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Sẵn sàng - Nhấn [Quét mạng] để tìm thiết bị";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDeviceCount
            // 
            this.lblDeviceCount.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblDeviceCount.Name = "lblDeviceCount";
            this.lblDeviceCount.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblDeviceCount.Size = new System.Drawing.Size(192, 24);
            this.lblDeviceCount.Text = "Thiết bị: 0 | Đang chặn: 0";
            // 
            // lblAdapterName
            // 
            this.lblAdapterName.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblAdapterName.Name = "lblAdapterName";
            this.lblAdapterName.Padding = new System.Windows.Forms.Padding(8, 0, 4, 0);
            this.lblAdapterName.Size = new System.Drawing.Size(175, 24);
            this.lblAdapterName.Text = "Card mạng: Chưa chọn";
            // 
            // ArpForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 554);
            this.Controls.Add(this.treeGridView1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(920, 460);
            this.Name = "ArpForm";
            this.Opacity = 0D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Phượng Lên Đồ V3.6 Master";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ArpForm_FormClosing);
            this.Load += new System.EventHandler(this.ArpForm_Load);
            this.Shown += new System.EventHandler(this.ArpForm_Shown);
            this.Resize += new System.EventHandler(this.ArpForm_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.treeGridView1)).EndInit();
            this.ContextMenuViews.ResumeLayout(false);
            this.SelfishNetTray.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private AdvancedDataGridView.TreeGridView treeGridView1;
        private System.Windows.Forms.ContextMenuStrip ContextMenuViews;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timerSpoof;
        private System.Windows.Forms.Timer timerUiFlush;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.NotifyIcon SelfishNetTrayIcon;
        private System.Windows.Forms.ToolStripMenuItem ViewMenuIP;
        private System.Windows.Forms.ToolStripMenuItem ViewMenuMAC;
        private System.Windows.Forms.ToolStripMenuItem ViewMenuDownload;
        private System.Windows.Forms.ToolStripMenuItem ViewMenuUpload;
        private System.Windows.Forms.ToolStripMenuItem ViewMenuDownloadCap;
        private System.Windows.Forms.ToolStripMenuItem ViewMenuUploadCap;
        private System.Windows.Forms.ToolStripMenuItem ViewMenuBlock;
        private System.Windows.Forms.ToolStripMenuItem ViewMenuSpoof;
        private System.Windows.Forms.ContextMenuStrip SelfishNetTray;
        private System.Windows.Forms.ToolStripMenuItem showToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private TreeGridColumn ColPCName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPCIP;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPCMac;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDownload;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColUpload;
        private DataGridViewNumericUpDownElements.DataGridViewNumericUpDownColumn ColDownCap;
        private DataGridViewNumericUpDownElements.DataGridViewNumericUpDownColumn ColUploadCap;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColBlock;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColSpoof;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private System.Windows.Forms.ToolStripButton toolStripButton3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton toolStripButton4;
        private System.Windows.Forms.ToolStripButton btnUnblockAll;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton btnReset;
        private System.Windows.Forms.ToolStripButton btnAdapter;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripLabel lblLimit;
        private System.Windows.Forms.ToolStripTextBox txtLimit;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblDeviceCount;
        private System.Windows.Forms.ToolStripStatusLabel lblAdapterName;
    }
}
