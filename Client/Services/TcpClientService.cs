using System;
using System.IO;
using System.Net.Sockets;
using Shared.Encryption;

namespace Client.Services
{
    public class TcpClientService
    {
        private readonly string         _host;
        private readonly int            _port;
        private readonly ICryptoService _crypto;

        public TcpClientService(string host, int port, ICryptoService crypto)
        {
            _host   = host;
            _port   = port;
            _crypto = crypto;
        }

        public void SendQuery(string query)
        {
            using var client = new TcpClient(_host, _port);
            using var stream = client.GetStream();
            using var reader = new StreamReader(stream);
            using var writer = new StreamWriter(stream) { AutoFlush = true };

            // Encrypt and send query
            var encrypted = _crypto.Encrypt(query);
            Console.WriteLine($"[Client] Sending (encrypted): {encrypted}");
            writer.WriteLine(encrypted);

            // Read all responses until connection closes
            Console.WriteLine("[Client] Responses from server:");
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                var decrypted = _crypto.Decrypt(line);
                Console.WriteLine($"  {decrypted}");
            }
        }
    }
}
