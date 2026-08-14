# Medical Form Intake Platform

ASP.NET Core 8 + Angular 19 Clean Architecture app for outreach clinic form extraction.

Integrations (free by default):
- **Azure AI Document Intelligence** — local extraction adapter; optional Azure free-tier keys
- **Payments** — mock/Stripe test $15 processing fee per form

```bash
dotnet run --project src/FormIntake.Api --urls http://127.0.0.1:5093
cd web && npm install && npm start -- --port 4206
```

## Authorship

Maintained by Finn6667.

## Testing

- **xUnit** — `dotnet test` (see `tests/`)
- **Jasmine + Karma** — `cd web && npm run test:ci`

Details: [TESTING.md](./TESTING.md)

## Docker

```bash
docker compose up --build
```

- API: `Dockerfile` (ASP.NET Core 8)
- Web: `Dockerfile.web` (Angular build + nginx)
