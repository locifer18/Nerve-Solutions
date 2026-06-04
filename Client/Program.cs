using System;
using Client.Services;
using Shared;
using Shared.Encryption;

namespace Client
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write($"Enter server host [{Constants.DefaultHost}]: ");
            var hostInput = Console.ReadLine();
            var host      = string.IsNullOrWhiteSpace(hostInput) ? Constants.DefaultHost : hostInput;

            Console.Write($"Enter server port [{Constants.DefaultPort}]: ");
            var portInput = Console.ReadLine();
            var port      = string.IsNullOrWhiteSpace(portInput) ? Constants.DefaultPort : int.Parse(portInput);

            var crypto = new AesCryptoService(Constants.EncryptionKey, Constants.EncryptionIV);
            var client = new TcpClientService(host, port, crypto);

            while (true)
            {
                Console.Write("\nEnter query (e.g. SetA-One) or 'exit' to quit: ");
                var query = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(query) || query.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    break;

                try
                {
                    client.SendQuery(query);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Client] Error: {ex.Message}");
                }
            }
        }
    }
}
