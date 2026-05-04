# PropFlow - Property Management SaaS Sample Project

This is a sample project for a cloud property-management 

It demonstrates:

- .NET 8 Web API
- Vue 3 + TypeScript frontend
- JWT authentication
- EF Core with SQLite
- Clean Architecture style separation
- Domain-driven design style entities
- Domain events
- Transactional outbox pattern
- Background event processor
- CORS correctly configured for Vite
- Swagger API testing
- MSTest unit tests
- Docker notes
- AWS/cloud-native architecture talking points

## Demo login

```text
Email: demo@propflow.local
Password: Password123!
```


## Run backend

Open:

```text
backend/PropFlow.sln
```

In Visual Studio:

1. Right-click `PropFlow.Api`.
2. Choose **Set as Startup Project**.
3. Press **F5**.
4. Swagger should open at:

```text
https://localhost:62250/swagger
```

Terminal option:

```bash
cd backend/src/PropFlow.Api
dotnet restore
dotnet run
```

Health check:

```text
https://localhost:62250/health
```

## Run frontend

```bash
cd frontend/propflow-vue
npm install
npm run dev
```

Frontend URL:

```text
http://localhost:5173/login
```

## Important frontend setting

The project includes this file:

```text
frontend/propflow-vue/.env
```

It contains:

```env
VITE_API_BASE_URL=https://localhost:62250
```

Do not put `/swagger` in this URL.

Correct:

```env
VITE_API_BASE_URL=https://localhost:62250
```

Wrong:

```env
VITE_API_BASE_URL=https://localhost:62250/swagger
```

If your backend runs on another port, update `.env` and restart `npm run dev`.

## If browser says Failed to fetch

Check these in order:

1. Backend Swagger is open:

```text
https://localhost:62250/swagger
```

2. Frontend `.env` has:

```env
VITE_API_BASE_URL=https://localhost:62250
```

3. Restart frontend after editing `.env`:

```bash
Ctrl + C
npm run dev
```

4. Trust local .NET HTTPS certificate:

```bash
dotnet dev-certs https --trust
```

5. In browser DevTools > Network, login should call:

```text
https://localhost:62250/api/auth/login
```

## Project structure

```text
PropFlow
├── backend
│   ├── PropFlow.sln
│   ├── src
│   │   ├── PropFlow.Domain
│   │   ├── PropFlow.Application
│   │   ├── PropFlow.Infrastructure
│   │   └── PropFlow.Api
│   └── tests
│       └── PropFlow.Tests
├── frontend
│   └── propflow-vue
└── docs
```

## Interview explanation

This sample is designed around a property-management domain similar to a real PropTech SaaS platform.

A property manager can:

- Log in
- View dashboard metrics
- View properties
- Add properties
- Raise maintenance requests
- Assign maintenance requests
- Resolve maintenance requests

The backend demonstrates senior-level concepts such as DDD, clean boundaries, async code, dependency injection, automated tests, outbox/event-driven patterns, and pragmatic architecture.
