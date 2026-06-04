using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Shared.Encryption;

namespace Server.Services
{
    public class TcpServerService
    {
        private readonly int               _port;
        private readonly IDataLookupService _lookupService;
        private readonly ICryptoService     _crypto;
        private TcpListener?               _listener;

        public TcpServerService(int port, IDataLookupService lookupService, ICryptoService crypto)
        {
            _port          = port;
            _lookupService = lookupService;
            _crypto        = crypto;
        }

        public void Start()
        {
            _listener = new TcpListener(IPAddress.Any, _port);
            _listener.Start();
            Console.WriteLine($"[Server] Listening on port {_port}...");

            while (true)
            {
                var client  = _listener.AcceptTcpClient();
                var handler = new ClientHandler(client, _lookupService, _crypto);

                // Each client runs on its own thread — supports multiple simultaneous clients
                var thread = new Thread(handler.Handle) { IsBackground = true };
                thread.Start();
            }
        }

        public void Stop()
        {
            _listener?.Stop();
            Console.WriteLine("[Server] Stopped.");
        }
    }
}
