# Local infrastructure

For now the project runs on what is installed on the development machine, not Docker
(agreed 9 Dec 2026; see docs/system-architecture.md, "Local development (current)").

| Piece | Local stand-in | Production (planned) |
| --- | --- | --- |
| Main database | SQL Server on `localhost`, database `SikkhaMontri` (schemas `admin`, `catalogue`, `identity`, `hangfire`) | Managed SQL Server |
| File database | SQL Server on `localhost`, database `SikkhaMontriFiles` | Separate database and login |
| Cache, rate limits | In-memory inside each service | Redis |
| Object storage | Local disk: `services/files/src/Files/App_Data/storage/{quarantine,public,private}` | S3-compatible (R2 / S3) + CDN |
| Virus scan | Fake scanner (rejects the EICAR test string) | ClamAV |
| SMS | Fake sender; codes readable at `GET http://localhost:5000/dev/sms-outbox` (Development only) | SMS gateway |
| Google sign-in | Fake verifier: ID token `fake-google:{sub}:{email}:{name}` | Google ID tokens |

## First run

```powershell
powershell -ExecutionPolicy Bypass -File infra/setup-local.ps1   # creates git-ignored secrets files
```

Then start the services (each creates and migrates its own database on first start in Development):

```bash
cd services/api   && dotnet run --project src/Api --launch-profile http     # http://localhost:5000
cd services/files && dotnet run --project src/Files --launch-profile http   # http://localhost:5100
npm install && npm run mobile                                               # http://localhost:8081
```

## Ports

| Port | Service |
| --- | --- |
| 5000 | Main API (Swagger at `/swagger`, Hangfire at `/hangfire`, health at `/health`) |
| 5100 | File Service (Swagger at `/swagger`, health at `/health`) |
| 8081 | Mobile app on the web (Expo) |
| 1433 | SQL Server |
