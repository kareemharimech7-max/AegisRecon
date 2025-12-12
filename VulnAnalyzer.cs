using System;

namespace AegisRecon
{
    public static class VulnAnalyzer
    {
        public static void Analyze(string banner)
        {
            string lowerBanner = banner.ToLower();

            // 1. Check for old FTP Backdoor
            if (lowerBanner.Contains("vsftpd 2.3.4"))
            {
                PrintRisk("CRITICAL", "vsFTPd 2.3.4 Backdoor detected.");
            }
            
            // 2. Check for Telnet
            else if (lowerBanner.Contains("telnet"))
            {
                PrintRisk("HIGH", "Telnet service detected (Cleartext credentials).");
            }

            // 3. Check for specific legacy IIS versions
            else if (lowerBanner.Contains("microsoft-iis/6.0"))
            {
                PrintRisk("MEDIUM", "Legacy IIS 6.0 detected (End of Life).");
            }

            // 4. Check for old PHP
            else if (lowerBanner.Contains("php/5."))
            {
                PrintRisk("MEDIUM", "Outdated PHP 5.x version detected.");
            }
        }

        private static void PrintRisk(string level, string message)
        {
            ConsoleColor color = level == "CRITICAL" ? ConsoleColor.Red : ConsoleColor.DarkYellow;
            
            Console.ForegroundColor = color;
            Console.WriteLine($"\t└── [{level}] {message}");
            Console.ResetColor();
        }
    }
}