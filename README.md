# VVS projekat – Tema 2: CI/CD pipeline i AI analiza padova testova

Predmet: Verifikacija i validacija softvera, 2026/2027.
Tim: Ahmed Spahić, Dino Tahirović, Imran Čustović, Amir Džafić.

Sistem pod testom (SUT) je jednostavan **To-Do REST API** (ASP.NET Core Minimal API, .NET 10, baza u memoriji). Fokus projekta je testiranje i CI, ne aplikacija.

## Struktura

```
src/TodoApi/                 # SUT: Minimal API, validacija, servis
tests/TodoApi.UnitTests/     # xUnit unit testovi (validator, servis)
tests/TodoApi.ApiTests/      # xUnit + WebApplicationFactory, black-box API testovi
.github/workflows/ci.yml     # GitHub Actions pipeline
docs/specifikacija-api.md    # funkcionalna specifikacija (osnova za black-box testove)
docs/test-slucajevi.md       # klase ekvivalencije, granične vrijednosti, tabela test slučajeva
docs/branch-protection.md    # Quality Gate: uputstvo za Branch Protection
docs/faza3/                  # protokol AI dijagnostike, rezultati i sirovi CI logovi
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

Na svaki push i pull request prema `main` workflow:

1. postavlja .NET SDK iz `global.json`,
2. radi `restore` i `build` (Release),
3. pokreće sve unit i API testove,
4. snima TRX i JUnit XML izvještaje i coverage kao artifact `test-results`,
5. objavljuje rezultate testova kao check "Test rezultati" (vidljivo u PR-u).

Job `build-and-test` je required status check za `main`, pa PR s palim testom ne može biti mergan (vidi `docs/branch-protection.md`).

## Faza 3: simulacija defekata i AI dijagnostika

| Scenarij | PR | Tip greške |
|---|---|---|
| 1 | [#1](https://github.com/ahmedspaahic/VVS-Tema2-CI-AI/pull/1) | logička greška (cjelobrojno dijeljenje u statistici) |
| 2 | [#2](https://github.com/ahmedspaahic/VVS-Tema2-CI-AI/pull/2) | konfiguracija okruženja (`global.json` fiksira SDK 9) |
| 3 | [#3](https://github.com/ahmedspaahic/VVS-Tema2-CI-AI/pull/3) | flaky test (nasumični prioritet 0–5) |

Postupak je u `docs/faza3/protokol-ai-dijagnostike.md`, a rezultati i uporedna tabela u `docs/faza3/rezultati.md`.

