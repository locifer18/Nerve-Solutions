using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using Shared;
using Shared.Encryption;

namespace Server.Services
{
    public class ClientHandler
    {
        private readonly TcpClient         _client;
        private readonly IDataLookupService _lookupService;
        private readonly ICryptoService     _crypto;

        public ClientHandler(TcpClient client, IDataLookupService lookupService, ICryptoService crypto)
        {
            _client        = client;
            _lookupService = lookupService;
            _crypto        = crypto;
        }

        public void Handle()
        {
            var endpoint = _client.Client.RemoteEndPoint;
            Console.WriteLine($"[Server] Client connected: {endpoint}");

            try
            {
                using var stream = _client.GetStream();
                using var reader = new StreamReader(stream);
                using var writer = new StreamWriter(stream) { AutoFlush = true };

                // Read encrypted query from client
                var encryptedQuery = reader.ReadLine();
                if (string.IsNullOrWhiteSpace(encryptedQuery)) return;

                var query = _crypto.Decrypt(encryptedQuery);
                Console.WriteLine($"[Server] Received (decrypted): {query}");

                var count = _lookupService.Lookup(query);

                if (count == null)
                {
                    // Send encrypted EMPTY
                    writer.WriteLine(_crypto.Encrypt(Constants.EmptyResponse));
                    Console.WriteLine($"[Server] Sent: {Constants.EmptyResponse}");
                }
                else
                {
                    for (int i = 0; i < count; i++)
                    {
                        var timeStamp = DateTime.Now.ToString(Constants.DateTimeFormat);
                        writer.WriteLine(_crypto.Encrypt(timeStamp));
                        Console.WriteLine($"[Server] Sent (encrypted): {timeStamp}");

                        if (i < count - 1)
                            Thread.Sleep(1000);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Server] Error handling client {endpoint}: {ex.Message}");
            }
            finally
            {
                _client.Close();
                Console.WriteLine($"[Server] Client disconnected: {endpoint}");
            }
        }
    }
}
