using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AegisRecon
{
    public class ScanController
    {
        private const int MaxConcurrency = 100; // Max threads
        private readonly SemaphoreSlim _semaphore;

        public ScanController()
        {
            _semaphore = new SemaphoreSlim(MaxConcurrency);
        }

        public async Task StartScanAsync(string ip, int startPort, int endPort)
        {
            var tasks = new List<Task>();
            Console.WriteLine($"[+] Scanning ports {startPort}-{endPort} with {MaxConcurrency} threads.\n");

            for (int port = startPort; port <= endPort; port++)
            {
                // Wait until a thread slot is available
                await _semaphore.WaitAsync();

                int currentPort = port;
                tasks.Add(Task.Run(async () =>
                {
                    try
                    {
                        // Instantiate the probe for this specific port
                        var probe = new PortProbe();
                        await probe.CheckPortAsync(ip, currentPort);
                    }
                    finally
                    {
                        // Release the thread slot
                        _semaphore.Release();
                    }
                }));
            }

            // Wait for all scanning threads to finish
            await Task.WhenAll(tasks);
        }
    }
}