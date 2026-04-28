# Pentaract

A self-hosted **file storage platform** built with **ASP.NET Core** and **React** — following Clean Architecture principles for scalable, maintainable file management with multi-user access control, API token authentication, and background worker support.

## Overview

Pentaract provides a complete file storage solution with S3-inspired semantics. Users create storage buckets, upload files, manage access permissions, and generate API tokens for programmatic access. Background storage workers handle async file processing, and a Telegram integration enables notification delivery.

## Features

- **Storage Buckets** — Create and manage named storage spaces
- **File Management** — Upload, download, browse, and delete files within storages
- **Access Control** — Per-storage permission grants for users
- **API Token Auth** — Generate scoped `ptk_...` API keys for programmatic access
- **User Management** — Admin panel for creating and managing platform users
- **Storage Workers** — Background workers with usage tracking and scheduling
- **JWT Authentication** — Secure session management via bearer tokens
- **Telegram Notifications** — Event-driven alerts via Telegram bot integration
- **Swagger UI** — Auto-generated API documentation at `/swagger`
- **Docker Support** — Containerized deployment with Docker Compose

## Architecture

Pentaract follows **Clean Architecture** with four layers:

```
Pentaract.Domain         ← Entities, interfaces, value objects, domain exceptions
Pentaract.Application    ← Use cases, DTOs, service interfaces
Pentaract.Infrastructure ← EF Core, persistence, background services, Telegram
Pentaract.Api            ← ASP.NET Core controllers, middleware, Swagger
```

## Tech Stack

### Backend

| Component | Technology |
|---|---|
| Framework | ASP.NET Core (.NET) |
| Language | C# |
| Architecture | Clean Architecture / DDD |
| Auth | JWT Bearer + API Key |
| ORM | Entity Framework Core |
| Background Jobs | Hosted Services |
| Notifications | Telegram Bot API |
| API Docs | Swagger / OpenAPI |

### Frontend

| Component | Technology |
|---|---|
| Framework | React 19 + Vite |
| Language | TypeScript 5 |
| Routing | React Router v7 |
| Data Fetching | TanStack Query v5 + Axios |
| Styling | Tailwind CSS v4 |

## Getting Started

### Backend

```bash
cd src/Pentaract.Api
dotnet restore
dotnet run
```

API available at `https://localhost:5001` · Swagger at `https://localhost:5001/swagger`.

### Frontend

```bash
cd client
npm install
npm run dev
```

Frontend available at `http://localhost:5173`.

### Docker

```bash
docker compose -f docker/docker-compose.yml up --build
```

## API Overview

| Module | Endpoints |
|---|---|
| Auth | Login, refresh |
| Storages | CRUD, list files |
| Files | Upload, download, delete |
| Access | Grant / revoke per-storage permissions |
| Storage Workers | Create, monitor, usage stats |
| API Tokens | Generate, revoke |
| Users | Admin CRUD |

## Project Structure

```
src/
  Pentaract.Api/
  Pentaract.Application/
  Pentaract.Infrastructure/
  Pentaract.Domain/
client/
  src/
    pages/        # StoragesPage, FilesPage, AccessPage, ...
    layouts/      # AppLayout
docker/
```

## License

MIT
