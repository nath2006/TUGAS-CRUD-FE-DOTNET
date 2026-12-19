# Product CRUD API (.NET 10 + MySQL)

## Run locally

1. Start MySQL in Laragon. The app defaults to local `127.0.0.1:3306`, user `root`, blank password, and database `tugas_crud_vue_dotnet`. This database was created for this project on this machine. The app creates the `products` table if absent; it does not create or migrate the database or alter an existing table.
2. In Git Bash:

```bash
cd 'C:/Users/LOQ/Documents/tugas-kuliah-sms-5/CRUD-Produk-VueDotNet/backend'
dotnet restore
dotnet run --no-launch-profile --urls http://localhost:5148
```

For a different machine, create a **new, unused** database first, without `IF NOT EXISTS`, to avoid reusing someone else's database. If the name is already taken, choose another. Override the connection using the environment variable `ConnectionStrings__Products`; provide your MySQL connection string in your own terminal/environment, not in committed files. Do not use a production database for this educational app. Root with a blank password is suitable only for the existing isolated local development setup.

## API

Base URL: `http://localhost:5148/api/products`. JSON fields: `id` (integer, server assigned), `name` (required, max 150), `code` (required, max 50, unique case-insensitively), `price` (nonnegative decimal with at most 2 places), `stock` (nonnegative integer). Example request:

```json
{"name":"Pensil","code":"P-001","price":12500.50,"stock":5}
```

- `GET /api/products` — array, 200
- `GET /api/products/{id}` — item, 200 or 404
- `POST /api/products` — create, 201 with Location and item
- `PUT /api/products/{id}` — replace all input fields, 200 with item or 404
- `DELETE /api/products/{id}` — 204 or 404

Invalid inputs return 400 validation details; duplicate code returns 409. Browser CORS allows only `http://localhost:5173`. No authentication; use only locally for coursework.

## Evidence

`evidence/api-results.json` contains 15 actual HTTP cases executed against the separate database `tugas_crud_test_7e28b91c`; `evidence/db-check.txt` records the database readback. `evidence/test_api.py` is a destructive test for a **fresh, isolated empty test database only**: it creates and deletes products, assumes an empty list, and must never be run against the application or another person's database. To rerun, create a new unique empty database, start a separate API instance on port 5148 with `ConnectionStrings__Products` pointing to it, then run `python evidence/test_api.py`. The test results file is overwritten on each run.
