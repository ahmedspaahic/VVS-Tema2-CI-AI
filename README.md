# VVS projekat – Tema 2: CI/CD pipeline i AI analiza padova testova

Predmet: Verifikacija i validacija softvera, 2026/2027.
Tim: Ahmed Spahić, Dino Tahirović, Imran Čustović, Amir Džafić.

Sistem pod testom (SUT) je jednostavan **To-Do REST API** (ASP.NET Core Minimal API, .NET 10, baza u memoriji). Fokus projekta je testiranje i CI, ne aplikacija.

## Struktura

```
src/TodoApi/                 # SUT: Minimal API, validacija, servis
tests/TodoApi.UnitTests/     # xUnit unit testovi (validator, servis)
tests/TodoApi.ApiTests/      # xUnit + WebApplicationFactory, black-box API testovi
docs/specifikacija-api.md    # funkcionalna specifikacija (osnova za black-box testove)
docs/test-slucajevi.md       # klase ekvivalencije, granične vrijednosti, tabela test slučajeva
```

## Pokretanje lokalno

Potreban je [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet restore TodoApi.slnx
dotnet build TodoApi.slnx
dotnet test TodoApi.slnx                  # svi testovi
dotnet run --project src/TodoApi          # API na http://localhost:5xxx
```

Primjer zahtjeva:

```bash
curl -X POST http://localhost:5000/api/todos \
  -H "Content-Type: application/json" \
  -d '{"title":"Napisati izvjestaj","priority":3}'
```

Konfiguracija: `Todo:MaxActiveItems` u `src/TodoApi/appsettings.json` ili env varijabla `Todo__MaxActiveItems` (1–1000).

## CI pipeline

Dolazi u Fazi 2.
