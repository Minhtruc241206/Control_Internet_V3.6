using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace SelfishNetv3
{
#pragma warning disable  // Falta el comentario XML para el tipo o miembro visible públicamente
    public class PcList : IDisposable
    {
        private delegateOnNewPC delOnNewPC;
        private delegateOnNewPC delOnPCRemove;

        private readonly object syncLock = new object();
        private readonly Dictionary<uint, PC> pcByIp = new Dictionary<uint, PC>();
        private readonly Dictionary<string, PC> pcByMac = new Dictionary<string, PC>();

        public ArrayList pclist;

        /// <summary>
        /// Maximum number of client PCs allowed (0 = unlimited).
        /// Gateway and Local PC are never blocked by this limit.
        /// </summary>
        public volatile int MaxClients = 0;

        public PcList()
        {
            pclist = new ArrayList();
        }

        private static uint IpBytesToUInt(byte[] ipBytes)
        {
            if (ipBytes == null || ipBytes.Length < 4)
            {
                return 0;
            }
            return ((uint)ipBytes[0] << 24) | ((uint)ipBytes[1] << 16) | ((uint)ipBytes[2] << 8) | ipBytes[3];
        }

        private static string MacBytesToKey(byte[] macBytes)
        {
            if (macBytes == null || macBytes.Length == 0)
            {
                return string.Empty;
            }
            return BitConverter.ToString(macBytes);
        }

        public int ClientCount
        {
            get
            {
                lock (syncLock)
                {
                    int count = 0;
                    for (int i = 0; i < pclist.Count; i++)
                    {
                        PC item = (PC)pclist[i];
                        if (!item.isGateway && !item.isLocalPc)
                        {
                            count++;
                        }
                    }
                    return count;
                }
            }
        }

        [return: MarshalAs(UnmanagedType.U1)]
        public bool addPcToList(PC pc)
        {
            if (pc == null || pc.ip == null)
            {
                return false;
            }

            uint ipKey = IpBytesToUInt(pc.ip.GetAddressBytes());
            string macKey = pc.mac != null ? MacBytesToKey(pc.mac.GetAddressBytes()) : string.Empty;
            delegateOnNewPC callbackToInvoke = null;

            lock (syncLock)
            {
                PC existing;
                if (pcByIp.TryGetValue(ipKey, out existing))
                {
                    existing.timeSinceLastRarp = DateTime.Now;
                    return false;
                }

                // Enforce max client limit before storing so memory/DNS/UI stay bounded
                int limit = MaxClients;
                if (limit > 0 && !pc.isGateway && !pc.isLocalPc)
                {
                    int currentClients = 0;
                    for (int i = 0; i < pclist.Count; i++)
                    {
                        PC item = (PC)pclist[i];
                        if (!item.isGateway && !item.isLocalPc)
                        {
                            currentClients++;
                        }
                    }
                    if (currentClients >= limit)
                    {
                        return false;
                    }
                }

                pclist.Add(pc);
                pcByIp[ipKey] = pc;
                if (!string.IsNullOrEmpty(macKey))
                {
                    pcByMac[macKey] = pc;
                }
                callbackToInvoke = delOnNewPC;
            }

            // Invoke callback OUTSIDE lock to prevent UI-thread deadlocks
            if (callbackToInvoke != null)
            {
                callbackToInvoke.Invoke(pc);
            }
            return true;
        }

        [return: MarshalAs(UnmanagedType.U1)]
        public bool removePcFromList(PC pc)
        {
            if (pc == null || pc.ip == null)
            {
                return false;
            }

            uint ipKey = IpBytesToUInt(pc.ip.GetAddressBytes());
            delegateOnNewPC callbackToInvoke = null;
            PC removed = null;

            lock (syncLock)
            {
                if (pcByIp.TryGetValue(ipKey, out removed))
                {
                    pcByIp.Remove(ipKey);
                    if (removed.mac != null)
                    {
                        string macKey = MacBytesToKey(removed.mac.GetAddressBytes());
                        if (!string.IsNullOrEmpty(macKey))
                        {
                            PC macEntry;
                            if (pcByMac.TryGetValue(macKey, out macEntry) && object.ReferenceEquals(macEntry, removed))
                            {
                                pcByMac.Remove(macKey);
                            }
                        }
                    }
                    pclist.Remove(removed);
                    callbackToInvoke = delOnPCRemove;
                }
            }

            if (removed != null)
            {
                if (callbackToInvoke != null)
                {
                    callbackToInvoke.Invoke(removed);
                }
                return true;
            }
            return false;
        }

        public List<PC> GetSnapshot()
        {
            lock (syncLock)
            {
                List<PC> snapshot = new List<PC>(pclist.Count);
                for (int i = 0; i < pclist.Count; i++)
                {
                    snapshot.Add((PC)pclist[i]);
                }
                return snapshot;
            }
        }

        public PC getRouter()
        {
            lock (syncLock)
            {
                for (int i = 0; i < pclist.Count; i++)
                {
                    PC item = (PC)pclist[i];
                    if (item.isGateway)
                    {
                        return item;
                    }
                }
                return null;
            }
        }

        public PC getLocalPC()
        {
            lock (syncLock)
            {
                for (int i = 0; i < pclist.Count; i++)
                {
                    PC item = (PC)pclist[i];
                    if (item.isLocalPc)
                    {
                        return item;
                    }
                }
                return null;
            }
        }

        public PC getPCFromIP(byte[] ip)
        {
            if (ip == null || ip.Length < 4)
            {
                return null;
            }
            uint ipKey = IpBytesToUInt(ip);
            lock (syncLock)
            {
                PC found;
                if (pcByIp.TryGetValue(ipKey, out found))
                {
                    return found;
                }
                return null;
            }
        }

        public PC getPCFromMac(byte[] Mac)
        {
            if (Mac == null || Mac.Length == 0)
            {
                return null;
            }
            string macKey = MacBytesToKey(Mac);
            lock (syncLock)
            {
                PC found;
                if (pcByMac.TryGetValue(macKey, out found))
                {
                    return found;
                }
                return null;
            }
        }

        public void ResetAllPacketsCount()
        {
            lock (syncLock)
            {
                for (int i = 0; i < pclist.Count; i++)
                {
                    PC item = (PC)pclist[i];
                    item.nbPacketReceivedSinceLastReset = 0;
                    item.nbPacketSentSinceLastReset = 0;
                }
            }
        }

        public void SetCallBackOnNewPC(delegateOnNewPC callback)
        {
            delOnNewPC = callback;
        }

        public void SetCallBackOnPCRemove(delegateOnNewPC callback)
        {
            delOnPCRemove = callback;
        }

        public void Dispose()
        {
            delOnNewPC = null;
            delOnPCRemove = null;
            GC.SuppressFinalize(this);
        }
    }
#pragma warning restore  // Falta el comentario XML para el tipo o miembro visible públicamente
}
