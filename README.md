# TCP Client-Server Application (C# .NET 8)

A multi-threaded TCP Client/Server application built in C# with AES-256 encryption on all messages.

## Features
- TCP Server listens for client connections on a configurable port
- Supports **multiple simultaneous clients** (thread-per-client)
- Server parses query string, looks up value from a data collection
- Server responds with current timestamps `n` times (1 second interval)
- **AES-256 encryption** on every message in both directions
- All inputs (host, port, query) are user configurable at runtime

## Project Structure
```
NERVE Solutions/
├── Shared/                          # Shared class library
│   ├── Constants.cs                 # Port, host, encryption key/IV
│   ├── Models/DataCollection.cs     # Server dataset (SetA - SetE)
│   └── Encryption/AesCryptoService.cs  # AES-256 encrypt/decrypt
├── Server/
│   ├── Services/DataLookupService.cs   # Query parser and data lookup
│   ├── Services/ClientHandler.cs       # Per-client connection handler
│   ├── Services/TcpServerService.cs    # TCP listener + thread spawner
│   └── Program.cs
└── Client/
    ├── Services/TcpClientService.cs    # Sends query, receives responses
    └── Program.cs
```

## Data Collection
```json
{
  "SetA": [{"One": 1, "Two": 2}],
  "SetB": [{"Three": 3, "Four": 4}],
  "SetC": [{"Five": 5, "Six": 6}],
  "SetD": [{"Seven": 7, "Eight": 8}],
  "SetE": [{"Nine": 9, "Ten": 10}]
}
```

## How to Run

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Start the Server
```bash
cd Server
dotnet run
# Enter port [5000]: press Enter
```

### Start the Client
```bash
cd Client
dotnet run
# Enter server host [127.0.0.1]: press Enter
# Enter server port [5000]: press Enter
# Enter query (e.g. SetA-One): SetA-Two
```

## Example

**Query:** `SetA-Two`
- `SetA` exists in collection → subset `{"One":1, "Two":2}`
- `Two` exists → value = `2`
- Server sends 2 timestamps, 1 second apart

**Client Output:**
```
[Client] Responses from server:
  09-05-2020 15:30:30
  09-05-2020 15:30:31
```

## Test Cases

| Query | Result |
|-------|--------|
| `SetA-One` | 1 timestamp |
| `SetA-Two` | 2 timestamps |
| `SetB-Four` | 4 timestamps |
| `SetE-Ten` | 10 timestamps |
| `SetA-Nine` | EMPTY |
| `SetZ-One` | EMPTY |

## Architecture & Design

- **Interface-driven design** — `ICryptoService`, `IDataLookupService`
- **SOLID principles** — Single Responsibility, Open/Closed, Dependency Inversion
- **DRY** — Shared project eliminates code duplication
- **Multi-threading** — Each client handled on its own thread

## Encryption

All messages are encrypted using **AES-256** before sending and decrypted on receipt.
Encrypted bytes are Base64-encoded for safe text transmission over the network.
