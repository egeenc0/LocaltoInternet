# LocalToInternet

An offline-first single-page application that lets users capture photos and text notes even without an internet connection. When connectivity returns, queued entries are automatically synchronized to a server.

## Features

- **Live camera capture** — uses `getUserMedia` to open the device camera and capture frames directly to base64
- **Real-time internet detection** — pings Google's favicon every 2 seconds; status shown as a badge in the header
- **Offline queue** — entries are saved to `localStorage` when offline or when the server is unreachable
- **Auto-sync** — as soon as internet returns, the queue is sent to the API in bulk and cleared
- **Admin panel** — server-side view with stats, manual refresh, auto-refresh, and delete

## Tech Stack

### Frontend (`localtointernet/`)
- Vue 3 + TypeScript
- Vite
- Vue Router
- Pinia
- Axios

### Backend (`backend/`)
- ASP.NET Core 10 Web API
- Entity Framework Core
- SQL Server (LocalDB)

## Getting Started

### Prerequisites
- Node.js 18+
- .NET 10 SDK
- SQL Server LocalDB (or modify the connection string in `backend/appsettings.json`)

### Run the backend
```bash
cd backend
dotnet run
```
API runs at `http://localhost:5112`.

### Run the frontend
```bash
cd localtointernet
npm install
npm run dev
```
App runs at `http://localhost:5173`.

## API Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| `GET` | `/api/entries` | List all synced entries |
| `POST` | `/api/entries` | Create a single entry |
| `POST` | `/api/entries/bulk` | Bulk insert (used by auto-sync) |
| `DELETE` | `/api/entries/{id}` | Delete an entry |
| `GET` | `/api/ping` | Health check |

## How Offline Sync Works

1. User taps **Save**.
2. App fetches `https://www.google.com/favicon.ico` with `mode: 'no-cors'` to verify connectivity.
3. If online → `POST /api/entries` directly.
4. If offline (or POST fails) → push entry into `localStorage['pending']`.
5. A 2-second interval in `App.vue` watches the online state. When it flips from `false` to `true`, `syncPending()` runs:
   - Reads the queue
   - Sends it via `POST /api/entries/bulk`
   - Clears `localStorage['pending']` on success

## Project Structure

```
LocaltoInternet/
├── backend/
│   ├── Controllers/EntriesController.cs
│   ├── Data/AppDbContext.cs
│   ├── Models/Entry.cs
│   ├── Program.cs
│   └── appsettings.json
└── localtointernet/
    ├── src/
    │   ├── App.vue            # Header, online badge, auto-sync
    │   ├── router/index.ts
    │   └── views/
    │       ├── HomeView.vue     # Camera + text + save
    │       ├── PendingView.vue  # Local queue view
    │       └── EntriesView.vue  # Server-side admin panel
    └── vite.config.ts
```

## License

MIT
