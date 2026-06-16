# SalmoGuard AI - MVP

This repository contains an MVP for SalmoGuard AI, an app to detect poultry vent abnormalities from images.

Services:
- Backend: ASP.NET Core Web API (net8.0)
- AI: FastAPI (Python) mock predictor
- Database: PostgreSQL
- Frontend: static HTML + Tailwind

Quick start (requires Docker & Docker Compose):

```bash
cd salmo_guard_mvp
docker-compose up --build
```

Backend will be available at `http://localhost:5000` and AI at `http://localhost:8000`.

Notes:
- The AI service is a simple heuristic mock for MVP demonstration. Replace with proper PyTorch/TensorFlow model.
- Run EF migrations or apply `db/schema.sql` to the Postgres DB.
