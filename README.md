# AnonymousChatApi

REST API for real-time anonymous chat rooms built with **ASP.NET Core (.NET 8)**, **PostgreSQL**, and **Entity Framework Core**. Supports instant push notifications via **Server-Sent Events (SSE)** and stateless authentication through custom JWT middleware without requiring email registration.

## Key Features

- **Anonymous Chat Management** — Create and delete chats, join/leave rooms, and exchange text and system notification messages (`ChatController`, `MessageController`, `UserController`).
- **Real-Time Delivery via SSE** — Push new messages and join notifications (`NewMessageEvent`, `UserJoinEvent`) to connected clients in real time without polling (`ServerSentEventController`, `UserEventHandler`).
- **Custom JWT Authentication Middleware** — Lightweight token-based authentication without email/password registration (`AuthenticationMiddleware`, `Jwt`).
- **PostgreSQL & EF Core Migrations** — Structured relational schema (`Chat`, `ChatUser`, `User`, `TextMessage`, `NotifyMessage`) managed via Entity Framework Core migrations.

## Project Structure

- `Controllers/` — REST endpoints (`ChatController`, `MessageController`, `UserController`) and SSE stream (`ServerSentEventController`)
- `Services/` — Event dispatch (`EventHandler`, `UserEventHandler`)
- `Databases/` — `AnonymousChatDbContext`, entities, and `Migrations/`
- `Jwt/` & `AuthenticationMiddleware.cs` — Custom JWT handling and request authentication
- `Models/` — Request payloads, DTOs, and real-time event models

## Tech Stack

- C#, .NET 8, ASP.NET Core Web API
- PostgreSQL, Entity Framework Core 8
- Server-Sent Events (SSE), Custom JWT Middleware

## Getting Started

1. Configure your PostgreSQL connection string and JWT options in `AnonymousChatApi/appsettings.json`.
2. Apply database migrations:
   ```bash
   dotnet ef database update --project AnonymousChatApi
   ```
3. Run the API:
   ```bash
   dotnet run --project AnonymousChatApi
   ```
