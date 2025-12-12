using System;
using System.Threading.Tasks;

namespace AegisRecon
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // ASCII Art and UI
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
   _               _      ____                      
  / \   ___  _ __ (_)___ |  _ \ ___  ___ ___  _ __  
 / _ \ / _ \| '_ \| / __|| |_) / _ \/ __/ _ \| '_ \ 
/ ___ \  __/| |_) | \__ \|  _ <  __/ (_| (_) | | | |
/_/   \_\___|| .__/|_|___/|_| \_\___|\___\___/|_| |_|
             |_|    v1.0 - Modular Vuln Scanner    
            ");
            Console.ResetColor();

            // Configuration Inputs
            string targetIp = "127.0.0.1";
            int startPort = 1;
            int endPort = 1024;

            Console.Write("Enter Target IP (default 127.0.0.1): ");
            string inputIp = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(inputIp)) targetIp = inputIp;

            Console.WriteLine($"\n[+] Initializing Aegis Engine for {targetIp}...");
            
            // Initialize and Run the Controller
            var controller = new ScanController();
            await controller.StartScanAsync(targetIp, startPort, endPort);

            Console.WriteLine("\n[+] Scan Complete. Press any key to exit.");
            Console.ReadKey();
        }
    }
}