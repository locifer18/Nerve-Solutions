using System;
using Server.Services;
using Shared;
using Shared.Encryption;

namespace Server
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write($"Enter port to listen on [{Constants.DefaultPort}]: ");
            var input = Console.ReadLine();
            var port  = string.IsNullOrWhiteSpace(input) ? Constants.DefaultPort : int.Parse(input);

            var crypto        = new AesCryptoService(Constants.EncryptionKey, Constants.EncryptionIV);
            var lookupService = new DataLookupService();
            var server        = new TcpServerService(port, lookupService, crypto);

            Console.WriteLine("[Server] Starting... Press Ctrl+C to stop.");
            server.Start();
        }
    }
}
