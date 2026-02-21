using System;
using System.Threading;

namespace KMBoxTester
{
    public static class Tester
    {
        public static void RunCircleTest(KMBoxClient client, int radius, int steps, int delayMs)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n [>] Starting circle test: Radius={radius}, Steps={steps}, Delay={delayMs}ms");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("     Press any key to stop...");
            Console.ResetColor();

            double angle = 0;
            double stepSize = (2 * Math.PI) / steps;

            double lastX = radius * Math.Cos(0);
            double lastY = radius * Math.Sin(0);

            while (!Console.KeyAvailable)
            {
                angle += stepSize;
                
                double targetX = radius * Math.Cos(angle);
                double targetY = radius * Math.Sin(angle);

                int deltaX = (int)Math.Round(targetX - lastX);
                int deltaY = (int)Math.Round(targetY - lastY);

                if (deltaX != 0 || deltaY != 0)
                {
                    client.SendMove(deltaX, deltaY);
                    lastX += deltaX;
                    lastY += deltaY;
                }

                Thread.Sleep(delayMs);
            }
            
            Console.ReadKey(true); // Consume the key
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" [x] Circle test stopped.");
            Console.ResetColor();
        }
    }
}
