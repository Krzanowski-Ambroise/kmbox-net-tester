using System.Net;
using System.Net.Sockets;
using System.Buffers.Binary;
using System.Diagnostics;

namespace KMBoxTester
{
    public class KMBoxClient : IDisposable
    {
        private readonly UdpClient _udpClient;
        private readonly IPEndPoint _endPoint;
        private readonly uint _mac;
        private uint _index = 0;
        private readonly Random _rng = new Random();
        private bool _isListening = true;
        
        public event Action<string, ConsoleColor>? OnLog;
        private TaskCompletionSource<bool>? _latencySignal;

        // Official OpCodes from kmboxNet.h
        public const uint cmd_connect = 0xaf3c2828;
        public const uint cmd_mouse_move = 0xaede7345;
        public const uint cmd_mouse_left = 0x9823AE8D;
        public const uint cmd_mouse_middle = 0x97a3AE8D;
        public const uint cmd_mouse_right = 0x238d8212;
        public const uint cmd_mouse_wheel = 0xffeead38;

        public const int HeaderSize = 16;
        public const int MousePayloadSize = 56;
        public const int TotalPacketSize = HeaderSize + MousePayloadSize; // 72 bytes

        public KMBoxClient(string ip, int port, string uuidHex, string? localIp = null)
        {
            _endPoint = new IPEndPoint(IPAddress.Parse(ip), port);
            
            if (!string.IsNullOrEmpty(localIp))
            {
                _udpClient = new UdpClient(new IPEndPoint(IPAddress.Parse(localIp), 0));
            }
            else
            {
                _udpClient = new UdpClient(0);
            }

            _mac = uint.Parse(uuidHex, System.Globalization.NumberStyles.HexNumber);
            _udpClient.Client.Blocking = false;
            _ = Task.Run(ReceiveLoop);
        }

        public async Task<bool> IsReachableAsync()
        {
            try
            {
                using var ping = new System.Net.NetworkInformation.Ping();
                var reply = await ping.SendPingAsync(_endPoint.Address, 500);
                return reply.Status == System.Net.NetworkInformation.IPStatus.Success;
            }
            catch { return false; }
        }

        private async Task ReceiveLoop()
        {
            while (_isListening)
            {
                try
                {
                    var result = await _udpClient.ReceiveAsync();
                    // Signal latency measurement if active
                    _latencySignal?.TrySetResult(true);
                }
                catch (ObjectDisposedException) { break; }
                catch (Exception) 
                { 
                    // Silent catch for background listening
                }
            }
        }

        public async Task<double> MeasureLatencyAsync()
        {
            _latencySignal = new TaskCompletionSource<bool>();
            byte[] packet = ConstructHeader(cmd_connect);
            
            var sw = Stopwatch.StartNew();
            _udpClient.Send(packet, packet.Length, _endPoint);
            
            var delayTask = Task.Delay(1000);
            var completedTask = await Task.WhenAny(_latencySignal.Task, delayTask);
            sw.Stop();

            double result = (completedTask == _latencySignal.Task) ? sw.Elapsed.TotalMilliseconds : -1;
            _latencySignal = null;
            return result;
        }

        private byte[] ConstructHeader(uint cmd)
        {
            byte[] packet = new byte[HeaderSize];
            BinaryPrimitives.WriteUInt32LittleEndian(packet.AsSpan(0, 4), _mac);
            BinaryPrimitives.WriteUInt32LittleEndian(packet.AsSpan(4, 4), (uint)_rng.Next());
            BinaryPrimitives.WriteUInt32LittleEndian(packet.AsSpan(8, 4), _index++);
            BinaryPrimitives.WriteUInt32LittleEndian(packet.AsSpan(12, 4), cmd);
            return packet;
        }

        public void SendConnect()
        {
            byte[] packet = ConstructHeader(cmd_connect);
            _udpClient.Send(packet, packet.Length, _endPoint);
        }

        public void SendMove(int x, int y)
        {
            byte[] packet = new byte[TotalPacketSize];
            ConstructHeader(cmd_mouse_move).CopyTo(packet, 0);
            BinaryPrimitives.WriteInt32LittleEndian(packet.AsSpan(16 + 4, 4), x);
            BinaryPrimitives.WriteInt32LittleEndian(packet.AsSpan(16 + 8, 4), y);
            _udpClient.Send(packet, packet.Length, _endPoint);
        }

        public void SendLeftClick(bool down)
        {
            byte[] packet = new byte[TotalPacketSize];
            ConstructHeader(cmd_mouse_left).CopyTo(packet, 0);
            BinaryPrimitives.WriteInt32LittleEndian(packet.AsSpan(16, 4), down ? 1 : 0);
            _udpClient.Send(packet, packet.Length, _endPoint);
        }

        public void Dispose()
        {
            _isListening = false;
            _udpClient?.Dispose();
        }
    }
}
