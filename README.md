# ChatSimple

[![Build](https://github.com/xDrRam/ChatSimple/actions/workflows/build.yml/badge.svg)](https://github.com/xDrRam/ChatSimple/actions/workflows/build.yml)

A desktop chat for several users at once, built with C#, TCP sockets and MySQL. It started as a university assignment.

## How it works

```mermaid
flowchart LR
    A[Client A] <-- TCP --> S[Server]
    B[Client B] <-- TCP --> S
    S -- parameterized INSERT --> D[(MySQL)]
```

- The server accepts many clients at the same time with `async`/`await`, without one thread per client.
- Each message is one line of text in the form `name: message`. The server forwards it to everyone except the sender.
- A `lock` protects the list of connected clients, because clients join and leave at any moment.
- Only the server uses the database. Clients never see its password.

## Run it

You need Windows, the .NET 10 SDK and Docker. In PowerShell:

```powershell
copy .env.example .env      # then choose your own passwords in .env
docker compose up -d
$env:CHAT_DB = "server=localhost;port=3307;user=ramda;password=YOUR_MYSQL_PASSWORD;database=chatdb"
dotnet run --project ChatSimple.csproj
```

The app opens a server window and a client window. Start the server on a port, then connect the client to that IP address and port.

## Known limits

- Messages travel without encryption, so use it only on a network you trust.
- There are no user accounts. Anyone can write any name.
- Old messages are saved but not shown when a client connects.
