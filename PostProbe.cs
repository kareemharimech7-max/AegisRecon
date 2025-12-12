using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace AegisRecon
{
    public class PortProbe
    {
        private const int TimeoutMilliseconds = 1000;

        public async Task CheckPortAsync(string ip, int port)
        {
            using (var tcpClient = new TcpClient())
            {
                var connectTask = tcpClient.ConnectAsync(ip, port);
                var timeoutTask = Task.Delay(TimeoutMilliseconds);

                var completedTask = await Task.WhenAny(connectTask, timeoutTask);

                if (completedTask == connectTask && tcpClient.Connected)
                {
                    // Port is Open
                    string banner = await GrabBannerAsync(tcpClient);
                    DisplayResult(port, banner);
                }
                // Implicitly ignores closed/filtered ports
            }
        }

        private async Task<string> GrabBannerAsync(TcpClient client)
        {
            try
            {
                var stream = client.GetStream();
                byte[] buffer = new byte[1024];
                
                // Only attempt read if stream supports it
                if (stream.CanRead)
                {
                    // Small delay to let the server send its greeting (SSH, FTP, etc.)
                    await Task.Delay(250);

                    // Note: If this were an HTTP scanner, we would send a HEAD request here.
                    
                    if (client.Available > 0)
                    {
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        return Encoding.ASCII.GetString(buffer, 0, bytesRead);
                    }
                }
            }
            catch
            {
                // Banner grabbing failed (timeout or protocol mismatch)
            }
            return string.Empty;
        }

        private void DisplayResult(int port, string banner)
        {
            // We lock Console to prevent text colors from bleeding into other threads
            lock (Console.Out)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"[OPEN] Port {port}: ");
                Console.ResetColor();

                if (!string.IsNullOrEmpty(banner))
                {
                    string cleanBanner = banner.Replace("\r", "").Replace("\n", " ").Trim();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Service: {cleanBanner}");
                    Console.ResetColor();
                    
                    // Pass the banner to the Analyzer
                    VulnAnalyzer.Analyze(cleanBanner);
                }
                else
                {
                    Console.WriteLine("No banner");
                }
            }
        }
    }
}