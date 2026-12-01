using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;

namespace WifiActivityIndicator
{
    public sealed class NetworkSnapshot
    {
        public bool Connected { get; set; }
        public string AdapterName { get; set; }
        public double DownloadBytesPerSec { get; set; }
        public double UploadBytesPerSec { get; set; }
        public long TotalDownloadedBytes { get; set; }
        public long TotalUploadedBytes { get; set; }

        public NetworkSnapshot()
        {
            AdapterName = "No active adapter";
        }
    }

    public sealed class NetworkMonitor
    {
        private readonly object _lock = new object();
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private long _lastRx;
        private long _lastTx;
        private double _lastSampleSeconds;
        private bool _hasSample;
        private long _sessionDownloaded;
        private long _sessionUploaded;
        private string _lastAdapterSignature = string.Empty;

        public NetworkSnapshot Update(bool monitorEthernet)
        {
            lock (_lock)
            {
                var now = _clock.Elapsed.TotalSeconds;
                var adapters = GetActiveAdapters(monitorEthernet);
                var snap = new NetworkSnapshot();

                if (adapters.Count == 0)
                {
                    _hasSample = false;
                    _lastRx = 0;
                    _lastTx = 0;
                    _lastAdapterSignature = string.Empty;
                    _lastSampleSeconds = now;
                    snap.Connected = false;
                    snap.AdapterName = monitorEthernet ? "No active Wi-Fi/Ethernet adapter" : "No active Wi-Fi adapter";
                    snap.TotalDownloadedBytes = _sessionDownloaded;
                    snap.TotalUploadedBytes = _sessionUploaded;
                    return snap;
                }

                long rx = 0;
                long tx = 0;
                var names = new List<string>();
                foreach (var ni in adapters)
                {
                    try
                    {
                        var stats = ni.GetIPStatistics();
                        rx += Math.Max(0, stats.BytesReceived);
                        tx += Math.Max(0, stats.BytesSent);
                        names.Add(ni.Name);
                    }
                    catch
                    {
                        // Ignore interfaces that disappear mid-read.
                    }
                }

                names.Sort(StringComparer.OrdinalIgnoreCase);
                snap.Connected = names.Count > 0;
                snap.AdapterName = names.Count == 0 ? "No active adapter" : string.Join(", ", names.ToArray());

                var signature = string.Join("|", adapters.Select(a => a.Id).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToArray());
                var elapsed = now - _lastSampleSeconds;
                if (elapsed < 0.001) elapsed = 0.001;

                if (!_hasSample || !string.Equals(signature, _lastAdapterSignature, StringComparison.OrdinalIgnoreCase))
                {
                    // First sample or adapter changed - establish baseline without creating a speed spike.
                    _lastRx = rx;
                    _lastTx = tx;
                    _lastSampleSeconds = now;
                    _hasSample = true;
                    _lastAdapterSignature = signature;
                    snap.DownloadBytesPerSec = 0;
                    snap.UploadBytesPerSec = 0;
                    snap.TotalDownloadedBytes = _sessionDownloaded;
                    snap.TotalUploadedBytes = _sessionUploaded;
                    return snap;
                }

                var deltaRx = rx - _lastRx;
                var deltaTx = tx - _lastTx;

                // If counters reset (adapter reset/reconnect), avoid negative/huge spikes.
                if (deltaRx < 0) deltaRx = 0;
                if (deltaTx < 0) deltaTx = 0;

                snap.DownloadBytesPerSec = deltaRx / elapsed;
                snap.UploadBytesPerSec = deltaTx / elapsed;

                _sessionDownloaded += deltaRx;
                _sessionUploaded += deltaTx;

                _lastRx = rx;
                _lastTx = tx;
                _lastSampleSeconds = now;
                _lastAdapterSignature = signature;

                snap.TotalDownloadedBytes = _sessionDownloaded;
                snap.TotalUploadedBytes = _sessionUploaded;
                return snap;
            }
        }

        private static List<NetworkInterface> GetActiveAdapters(bool monitorEthernet)
        {
            var list = new List<NetworkInterface>();
            NetworkInterface[] all;
            try
            {
                all = NetworkInterface.GetAllNetworkInterfaces();
            }
            catch
            {
                return list;
            }

            foreach (var ni in all)
            {
                try
                {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    var type = ni.NetworkInterfaceType;
                    bool isWifi = type == NetworkInterfaceType.Wireless80211;
                    bool isEthernet = type == NetworkInterfaceType.Ethernet || type == NetworkInterfaceType.GigabitEthernet;
                    if (!isWifi && !(monitorEthernet && isEthernet)) continue;
                    if (type == NetworkInterfaceType.Loopback || type == NetworkInterfaceType.Tunnel) continue;
                    list.Add(ni);
                }
                catch
                {
                    // Ignore problematic interfaces.
                }
            }

            return list;
        }
    }
}
