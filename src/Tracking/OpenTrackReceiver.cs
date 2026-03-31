using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using BepInEx.Logging;

namespace TLDHead.Tracking
{
    /// <summary>
    /// Listens for OpenTrack UDP packets on a background thread and exposes
    /// the latest <see cref="TrackingData"/> for consumption on the main thread.
    ///
    /// Packet format (AITrack / OpenTrack): 48 bytes, 6 little-endian doubles
    ///   [0..7]   X   position (cm)
    ///   [8..15]  Y   position (cm)
    ///   [16..23] Z   position (cm)
    ///   [24..31] Yaw   (degrees)
    ///   [32..39] Pitch (degrees)
    ///   [40..47] Roll  (degrees)
    /// </summary>
    public sealed class OpenTrackReceiver : IDisposable
    {
        private const int PacketSize = 48;

        private readonly ManualLogger _log;
        private Thread? _thread;
        private UdpClient? _udp;
        private volatile bool _running;

        // Written exclusively by the UDP thread; read by the main thread.
        private TrackingData _latest;

        public TrackingData Latest => _latest;
        public bool IsRunning => _running;

        public OpenTrackReceiver(ManualLogger log)
        {
            _log = log;
        }

        public void Start(int port)
        {
            if (_running) return;

            try
            {
                _udp = new UdpClient(new IPEndPoint(IPAddress.Loopback, port));
                _udp.Client.ReceiveTimeout = 500; // unblock every 500 ms to check _running
            }
            catch (Exception ex)
            {
                _log.LogError($"[TLDHead] Failed to bind UDP port {port}: {ex.Message}");
                return;
            }

            _running = true;
            _thread = new Thread(ReceiveLoop) { IsBackground = true, Name = "TLDHead-UDP" };
            _thread.Start();
            _log.LogInfo($"[TLDHead] OpenTrack receiver started on port {port}");
        }

        public void Stop()
        {
            _running = false;
            _udp?.Close();
            _thread?.Join(1000);
            _thread = null;
            _log.LogInfo("[TLDHead] OpenTrack receiver stopped");
        }

        public void Dispose() => Stop();

        // ── Private ──────────────────────────────────────────────────────────

        private void ReceiveLoop()
        {
            var endpoint = new IPEndPoint(IPAddress.Any, 0);

            while (_running)
            {
                try
                {
                    byte[] data = _udp!.Receive(ref endpoint);
                    if (data.Length >= PacketSize)
                        _latest = Parse(data);
                }
                catch (SocketException ex) when (ex.SocketErrorCode == SocketError.TimedOut)
                {
                    // Expected — just looping to check _running
                }
                catch (Exception ex) when (_running)
                {
                    _log.LogWarning($"[TLDHead] UDP receive error: {ex.Message}");
                }
            }
        }

        private static TrackingData Parse(byte[] data) => new TrackingData
        {
            X     = BitConverter.ToDouble(data, 0),
            Y     = BitConverter.ToDouble(data, 8),
            Z     = BitConverter.ToDouble(data, 16),
            Yaw   = BitConverter.ToDouble(data, 24),
            Pitch = BitConverter.ToDouble(data, 32),
            Roll  = BitConverter.ToDouble(data, 40),
        };
    }
}
