# DeltaX - FAQ Assistant (Backend)

This is a minimal ASP.NET Core Web API backend for a FAQ Assistant. It targets .NET 8 and uses PostgreSQL via EF Core.

Getting started (development)

Prerequisites:
- .NET 8 SDK
- Docker + Docker Compose

1) Start Postgres:

```bash
docker-compose up -d
```


2) Apply schema (once Postgres is ready):

```bash
psql "host=localhost port=5432 dbname=deltax_faq user=postgres password=postgres" -f sql/schema.sql
psql "host=localhost port=5432 dbname=deltax_faq user=postgres password=postgres" -f sql/seed.sql
```

If you get psql not defined, Run below command
```
sudo apt update && sudo apt install -y postgresql-client
```

Run the backend (development)

```bash
# from repository root
export ASPNETCORE_URLS="http://localhost:5001"
export GEMINI_API_KEY="your_gemini_api_key_here"
dotnet run --project src/DeltaX.FAQ
```

Notes:
- The frontend `wwwroot/index.html` uses a relative `API_BASE` (`/api`) so it will call the backend on the same host and port the app is served from.
- If port 5000 is already in use on your machine, set `ASPNETCORE_URLS` to a free port (example above uses `5001`).
- `GEMINI_API_KEY` is optional; if not set the AI suggestion endpoint will return a friendly fallback message. To enable AI suggestions set the environment variable to a valid key prior to running the app.
- To apply schema/seed only once (or to reinitialize), use the `psql` commands above after Postgres is ready.
