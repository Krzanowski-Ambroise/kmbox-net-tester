using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace KMBoxTester
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.Clear();
            PrintHeader();

            var config = ConfigManager.Load();
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(" 󰇄 ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"KMBox IP (default: {config.Ip}): ");
            string ip = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ip)) ip = config.Ip;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(" 󰒋 ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"Port (default: {config.Port}): ");
            string portInput = Console.ReadLine();
            if (!int.TryParse(portInput, out int port)) port = config.Port;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(" 󰡱 ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"UUID/MAC [Current: {config.Uuid}]: ");
            string uuid = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(uuid)) uuid = config.Uuid;
            
            if (string.IsNullOrWhiteSpace(uuid))
            {
                PrintStatus("Error: UUID is required.", ConsoleColor.Red);
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(" 󰒍 ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Local PC IP: ");
            string localIp = Console.ReadLine() ?? "";

            config.Ip = ip;
            config.Port = port;
            config.Uuid = uuid;
            ConfigManager.Save(config);

            try
            {
                using var client = new KMBoxClient(ip, port, uuid, localIp);
                client.OnLog += (msg, col) => 
                {
                    if (msg.StartsWith("SENT CONNECT")) return; 
                    PrintStatus(msg, col);
                };
                
                Console.WriteLine("\n " + new string('─', 50));
                PrintStatus("SYNCING WITH HARDWARE...", ConsoleColor.Cyan);
                
                if (await client.IsReachableAsync())
                {
                    PrintStatus("DEVICE REACHABLE", ConsoleColor.Green);
                    client.SendConnect();
                    PrintStatus("HANDSHAKE DISPATCHED", ConsoleColor.DarkCyan);
                }
                else
                {
                    PrintStatus("DEVICE UNREACHABLE - CHECK CABLES", ConsoleColor.Red);
                }
                Console.WriteLine(" " + new string('─', 50));

                while (true)
                {
                    Console.WriteLine("\n   [1] QUICK MOVE (100, 100)");
                    Console.WriteLine("   [2] CIRCLE TEST (FLUIDITY)");
                    Console.WriteLine("   [3] TEST CLICK LEFT");
                    Console.WriteLine("   [4] PROFESSIONAL DIAGNOSTICS (NEW)");
                    Console.WriteLine("   [5] TERMINATE");
                    
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("\n COMMAND > ");
                    Console.ResetColor();
                    
                    string choice = Console.ReadLine();

                    if (choice == "1") client.SendMove(100, 100);
                    else if (choice == "2") Tester.RunCircleTest(client, 200, 100, 10);
                    else if (choice == "3") 
                    {
                        client.SendLeftClick(true);
                        await Task.Delay(50);
                        client.SendLeftClick(false);
                    }
                    else if (choice == "4")
                    {
                        await RunDiagnostics(client);
                    }
                    else if (choice == "5") break;
                }
            }
            catch (Exception ex)
            {
                PrintStatus($"SYSTEM FAILURE: {ex.Message}", ConsoleColor.Red);
            }

            PrintStatus("SHUTTING DOWN...", ConsoleColor.Yellow);
            await Task.Delay(800);
        }

        private static async Task RunDiagnostics(KMBoxClient client)
        {
            Console.Clear();
            PrintHeader();
            Console.WriteLine(" [󰚀] RUNNING PROFESSIONAL NETWORK DIAGNOSTICS...");
            Console.WriteLine(" [󰚀] MEASURING RTT (ROUND TRIP TIME) - PLEASE WAIT\n");

            List<double> latencies = new List<double>();
            int samples = 10;
            int successful = 0;

            for (int i = 0; i < samples; i++)
            {
                double ms = await client.MeasureLatencyAsync();
                if (ms >= 0)
                {
                    latencies.Add(ms);
                    successful++;
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine($"     Sample {i + 1}: {ms:F2} ms");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"     Sample {i + 1}: TIMEOUT/LOST");
                }
                await Task.Delay(100);
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n ╔════════════ DIAGNOSTIC RESULTS ════════════╗");
            
            if (latencies.Count > 0)
            {
                double avg = latencies.Average();
                double min = latencies.Min();
                double max = latencies.Max();
                double jitter = max - min;
                double loss = ((samples - successful) / (double)samples) * 100;

                Console.WriteLine($" ║  Average Latency : {avg,8:F2} ms           ║");
                Console.WriteLine($" ║  Minimum RTT     : {min,8:F2} ms           ║");
                Console.WriteLine($" ║  Maximum RTT     : {max,8:F2} ms           ║");
                Console.WriteLine($" ║  Jitter          : {jitter,8:F2} ms           ║");
                Console.WriteLine($" ║  Packet Loss     : {loss,8:F2} %            ║");
                
                Console.Write(" ║  Rating          : ");
                if (avg < 1.0) { Console.ForegroundColor = ConsoleColor.Green; Console.Write("GODLIKE (ULTRA LOW)"); }
                else if (avg < 3.0) { Console.ForegroundColor = ConsoleColor.Green; Console.Write("EXCELLENT (FAST)"); }
                else if (avg < 7.0) { Console.ForegroundColor = ConsoleColor.Yellow; Console.Write("GOOD (STABLE)"); }
                else { Console.ForegroundColor = ConsoleColor.Red; Console.Write("POOR (LAGGY)"); }
                
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("    ║");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" ║  NO DATA RECEIVED - CONNECTION UNSTABLE    ║");
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(" ╚════════════════════════════════════════════╝");
            Console.ResetColor();

            Console.WriteLine("\n Press any key to return to menu...");
            Console.ReadKey(true);
            Console.Clear();
            PrintHeader();
        }

        private static void PrintHeader()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(@"   █▄▀ █▀▄▀█ █▄▄ █▀█ ▀▄▀   █▄░█ █▀▀ ▀█▀");
            Console.WriteLine(@"   █░█ █░▀░█ █▄█ █▄█ █░█   █░▀█ ██▄ ░█░");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine(@"      ╔════════════════════════════════════════╗");
            Console.WriteLine(@"      ║         OFFICIAL NET PROTOCOL          ║");
            Console.WriteLine(@"      ║           MADE BY AMBROISE             ║");
            Console.WriteLine(@"      ╚════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        private static void PrintStatus(string message, ConsoleColor color)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" [");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("󰚀");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("] ");
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
