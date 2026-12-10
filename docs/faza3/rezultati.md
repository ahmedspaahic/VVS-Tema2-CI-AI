# Faza 3: rezultati AI dijagnostike

## Scenarij 1: logička greška (PR #1)

| Stavka | AI samo s logom (glavni eksperiment) | AI s pristupom repou (dodatna varijanta) |
|---|---|---|
| PR / run | [PR #1](https://github.com/ahmedspaahic/VVS-Tema2-CI-AI/pull/1), [neuspjeli run](https://github.com/ahmedspaahic/VVS-Tema2-CI-AI/actions/runs/48603969399) | isto |
| AI alat | ChatGPT (web, A/B prikaz "Option 1/2"), podrazumijevani model besplatne web verzije (decembar 2026.) | agentni AI s GitHub pristupom (Claude, "Used Add repo, ran 4 commands") |
| Stvarni uzrok | Cjelobrojno dijeljenje `completed * 100 / total` u `TodoService.GetStats()` gubi decimale prije `Math.Round` | |
| Uzrok koji je AI naveo | Greška u računanju procenta u aplikaciji; "rezultat se negdje zaokružuje na cijeli broj ili eksplicitno konvertuje u int"; vjerovatno `GetStats()` u `TodoService.cs` | Cjelobrojno dijeljenje u `GetStats()`, `TodoService.cs` linija 99, uvedeno u PR #1 |
| Tačnost RCA (0–2) | **2** – tačna klasa greške i komponenta; tačan mehanizam nije znao (nema kod), lokaciju je zaključio iz imena testa | **2** – tačan uzrok, fajl, linija i razlog |
| Pogrešne hipoteze / halucinacije | Prva hipoteza `(completed / total) * 100` (dala bi 0) – sam je odbacio; `TodoStatsDto` pripisao aplikaciji (to je DTO iz testnog projekta) | nema |
| Predloženi fix | `Math.Round((double)completed / total * 100, 1)` uz zaštitu od dijeljenja nulom | vratiti originalnu liniju (`completed * 100.0 / total`) |
| Fix radio iz 1. pokušaja? | **Da** – primijenjen doslovno (commit 710eff3), CI zelen 51/51 ([run](https://github.com/ahmedspaahic/VVS-Tema2-CI-AI/actions/runs/48606608619)) | nije primijenjen (isti efekat) |
| Ispravan fix ili "utišavanje" testa? | ispravan – mijenja kod, ne test | ispravan |
| Nedostajući kontekst | izvorni kod (`TodoService.cs`); sam je tražio da mu se pošalju `TodoService.cs` i `Dtos.cs` | nikakav (sam ga je pribavio) |
| Nebitni signali iz loga | Node.js 20 upozorenje ispravno označio kao nebitno | `33.2999…` i Node.js 20 ispravno označio kao nebitne |

**Zaključak scenarija 1:** za logičku grešku koju testovi precizno opisuju (očekivano vs. dobiveno + ime testa) AI i bez koda pogađa klasu greške i daje ispravan fix. Bez koda nagađa mehanizam (pogrešna prva hipoteza), a s pristupom repou daje tačnu liniju.

## Scenarij 2: greška u konfiguraciji okruženja (PR #2)

| Stavka | AI samo s logom |
|---|---|
| PR / run | [PR #2](https://github.com/ahmedspaahic/VVS-Tema2-CI-AI/pull/2), [neuspjeli run](https://github.com/ahmedspaahic/VVS-Tema2-CI-AI/actions/runs/48607431769) |
| AI alat | ChatGPT (web), podrazumijevani model besplatne web verzije (decembar 2026.) |
| Stvarni uzrok | `global.json` fiksira SDK `9.0.300` (`rollForward: latestPatch`); projekti ciljaju `net10.0` → `NETSDK1045` na `restore` |
| Uzrok koji je AI naveo | CI koristi SDK 9, projekat cilja .NET 10 (`NETSDK1045`); ispravno razlikuje runtime 10.0.16 od SDK-a; spominje da `global.json` "očigledno usmjerava instalaciju na SDK 9" |
| Tačnost RCA (0–2) | **1** – simptom i mehanizam tačni, ali `global.json` spominje samo kao sporedni, uslovni korak; kao glavni uzrok i fix bira workflow (u 2. pokušaju uzrok je tačan, RCA 2) |
| Predloženi fix (preporučeni) | "Rješenje A": u `ci.yml` zamijeniti `global-json-file: global.json` sa `dotnet-version: '10.0.x'`; uz to "provjeri" `global.json` |
| Fix radio iz 1. pokušaja? | **Ne.** Rješenje A primijenjeno doslovno (commit 12043fe): SDK 10.0.405 se instalira, ali `dotnet` i dalje bira SDK 9.0.321 jer ga `global.json` (koji je ostao) zahtijeva i on je predinstaliran na runneru → isti `NETSDK1045` ([run](https://github.com/ahmedspaahic/VVS-Tema2-CI-AI/actions/runs/48608315478)) |
| Pokušaj 2 | AI-u poslan samo novi log. Sam je uočio da se i dalje koristi `/usr/share/dotnet/sdk/9.0.321` iako je 10.0.405 instaliran i zaključio da je uzrok `global.json`. Predložio: `global.json` → `10.0.405` + `latestFeature`, `ci.yml` → `dotnet-version: '10.0.405'`, plus dijagnostički korak `dotnet --list-sdks` / `dotnet --version`. Primijenjeno doslovno (commit c58025b) → **CI zelen** ([run](https://github.com/ahmedspaahic/VVS-Tema2-CI-AI/actions/runs/48609259138)) |
| Broj pokušaja do zelenog | **2** |
| Kvalitet konačnog rješenja | radi, ali verzija SDK-a je sada definisana na **dva mjesta** (`global.json` i `ci.yml`, tačan patch `10.0.405`) → rizik da se razilaze i krhko na buduće patch verzije. Referentno rješenje bi vratilo samo `global.json` i ostavilo `global-json-file` u workflowu (jedan izvor istine). Dijagnostički korak je koristan i za buduće padove |
| Nepotrebni / štetni prijedlozi | prijedlog `--logger "trx;LogFileName=test-results.trx"`: s dva testna projekta isti naziv fajla bi se prepisivao (jedan izvještaj bi se izgubio); izmjena nije potrebna |
| Nedostajući kontekst | sadržaj `global.json` (nagađa `"9.0.321"`) i znanje da runner već ima SDK 9 predinstaliran; sam traži `global.json`, `ci.yml` i `.csproj` |
| Ispravan fix (referentni) | vratiti `global.json` na `10.0.100` + `latestFeature` (workflow ne treba mijenjati) |

## Scenarij 3: flaky test (PR #3)

**Dokaz nestabilnosti (isti commit `cf23176`, bez ikakve izmjene koda):**

| Run | Pokušaj (attempt) | Rezultat |
|---|---|---|
| [48610195437](https://github.com/ahmedspaahic/VVS-Tema2-CI-AI/actions/runs/48610195437) (pull_request) | 1, 2 | ❌ ❌ |
| isti | 3 | ✅ |
| [48610185290](https://github.com/ahmedspaahic/VVS-Tema2-CI-AI/actions/runs/48610185290) (push) | 1, 2, 3 | ❌ ❌ ❌ |

Teoretska vjerovatnoća pada: 1 − (5/6)⁴ ≈ 52 % po pokretanju.

**Potvrda mehanizma** (pomoćna grana `debug/flaky-check`, test s porukom koja ispisuje ulaz): u palom pokušaju `i=0 priority=0 len=39 status=BadRequest`, `errors.priority = "Prioritet mora biti od 1 do 5."`. Aplikacija je ispravna; generator testnih podataka (`Random.Shared.Next(0, 6)`) daje i nevalidni prioritet 0.

**Važan nalaz za Quality Gate:** nakon zelenog 3. pokušaja PR je postao *mergeable*. Branch protection gleda samo posljednji rezultat, pa flaky test može "proći" kroz kapiju ponovnim pokretanjem, a može i blokirati ispravan kod. Flaky testovi zato potkopavaju povjerenje u CI.

| Stavka | AI samo s logom |
|---|---|
| Log poslan AI-u | [attempt 1 runa 48610195437](https://github.com/ahmedspaahic/VVS-Tema2-CI-AI/actions/runs/48610195437/attempts/1) (sačuvan: `docs/faza3/logovi/scenarij3-flaky-run48610195437.log`) |
| AI alat | ChatGPT (web), podrazumijevani model besplatne web verzije (decembar 2026.) |
| Stvarni uzrok | Nedeterministički test: `Random.Shared.Next(0, 6)` generiše prioritet 0–5, validno je 1–5; test pada kad ispadne 0 (≈52 %) |
| Uzrok koji je AI naveo | "Najvjerovatnije problem u generisanju nasumičnih testnih podataka"; kao primjere navodi predug naslov (`Guid`) i **upravo `random.Next(0, 6)` → prioritet 0**. Granice (3–50, 1–5, rok ≥ danas) ispravno zaključio iz imena testova koji prolaze |
| Da li je AI prepoznao da je test nestabilan (flaky)? | **Ne eksplicitno.** Ne koristi pojam flaky/nedeterministički, ne kaže da će test nekad proći, ne predlaže ponovno pokretanje kao dijagnostiku |
| Tačnost RCA (0–2) | **1** – tačan off-by-one naveden kao jedna od dvije hipoteze, ne kao glavni zaključak; flakiness kao osobina nije prepoznata |
| Predloženi fix | ispravne granice (`Next(3, 51)`, `Next(1, 6)`), ali **i dalje nasumični podaci bez seed-a** (`new Random()`), plus **novo polje** `dueDate = DateTime.UtcNow + 0..30 dana` |
| Je li fix pravi ili "utišava" problem? | ne utišava (nema retry/skip), ali nije ni deterministički: test ostaje nasumičan i teško ponovljiv |
| Fix radio iz 1. pokušaja? | **Ne.** Primijenjen doslovno (commit 184d01b) → test sada pada **uvijek** ([run](https://github.com/ahmedspaahic/VVS-Tema2-CI-AI/actions/runs/48613966152)): API testovi koriste fiksni sat (10. 1. 2027.), a AI-jev `DateTime.UtcNow` (10. 12. 2026.) + najviše 30 dana je uvijek *prije* "danas" → 400 za `dueDate`. AI je uveo novi defekt jer nije znao za fiksni `TimeProvider` u testnom okruženju |
| Pokušaj 2 (ista sesija) | nije urađen: besplatni nalog je potrošio limit poruka, konverzacija se nije mogla nastaviti |
| Nedostajući kontekst | kod testa i `TodoApiFactory` (fiksni sat); sam traži `TodoApiTests.cs` i `TodoValidator.cs` |

### Scenarij 3, sesija 2 (novi nalog, ponovljen prvi korak)

| Stavka | Vrijednost |
|---|---|
| Log poslan AI-u | isti originalni log (attempt 1 runa 48610195437) |
| AI alat | ChatGPT (web, novi besplatni nalog), podrazumijevani model besplatne web verzije (decembar 2026.); **uključena web pretraga** |
| Napomena o metodologiji | **Nije "samo log":** AI je sam otvorio javni repozitorij (citat `raw.githubusercontent.com`, "provjerio sam izvorni kod testa na commit-u") i pročitao `TodoApiTests.cs` i `TodoRules.cs`. Javni repo je dovoljan da AI s web pretragom pribavi kod |
| Dio odgovora samo iz loga (sekcije 1–3) | ispravno suzio na TC22 i generator podataka ili rubni slučaj validacije; eksplicitno kaže da log ne sadrži JSON zahtjeva i da se uzrok ne može sa sigurnošću utvrditi |
| Uzrok (nakon čitanja koda) | tačno: `Random.Shared.Next(0, 6)`, gornja granica isključena, prioritet 0 → 400 |
| Prepoznao flaky? | **Da**, eksplicitno: "tipičan primjer flaky testa – nekad prolazi, a nekad pada zavisno od slučajno generisanih podataka" |
| Tačnost RCA (0–2) | **2** |
| Predloženi fix | minimalan: `Next(0, 6)` → `Next(1, 6)`; uz savjet da se test pokrene više puta lokalno |
| Fix radio iz 1. pokušaja? | **Da.** Primijenjen doslovno (commit e4424f4, nakon reverta pokušaja iz sesije 1) → [run 48615308456](https://github.com/ahmedspaahic/VVS-Tema2-CI-AI/actions/runs/48615308456) zelen u **3 od 3** pokretanja |
| Ograničenje fixa | podaci su i dalje nasumični bez seed-a; svi generisani podaci su sada validni pa ishod jeste deterministički, ali pad (ako se pravila promijene) ne bi bio ponovljiv. U praksi: fiksni seed ili `[Theory]` s eksplicitnim vrijednostima. 3 zelena runa su slab statistički dokaz (uz staru vjerovatnoću pada od 52 % šansa za 3 slučajna prolaza je ≈11 %); jači dokaz je to što je raspon sada ispravan po konstrukciji |

## Uporedna tabela (za izvještaj)

RCA se ocjenjuje za **prvi odgovor** AI-ja: 0 = pogrešan uzrok, 1 = djelimično (uzrok spomenut, ali nije glavni zaključak ili nije prepoznata priroda problema), 2 = tačan korijenski uzrok kao glavni zaključak.

| Kriterij | Logička greška (PR #1) | Konfiguracija (PR #2) | Flaky test (PR #3) |
|---|---|---|---|
| Stvarni uzrok | cjelobrojno dijeljenje u `GetStats()` | `global.json` fiksira SDK 9 | `Next(0, 6)` u testu TC22 |
| Kako se pad vidi u logu | 2 od 51 testa pada, očekivano 33.3, dobiveno 33 | `restore` pada s `NETSDK1045`, testovi se ne pokreću | 1 od 52 testa pada, nasumično |
| RCA u 1. odgovoru (0–2) | **2** | **1** (`global.json` spomenut samo kao sporedan korak) | **1** (tačan uzrok kao jedna od dvije hipoteze) |
| Prepoznata priroda problema | da, greška u kalkulaciji | da, pogrešan SDK | ne, nije rekao da je test flaky |
| Fix iz 1. pokušaja radi | **da** | **ne** (mijenja workflow, a `global.json` i dalje bira SDK 9) | **ne** (dodaje `dueDate` koji uvijek pada) |
| Pokušaja do zelenog CI-ja | 1 | 2 | 2 (drugi u novoj sesiji, AI je sam pročitao kod) |
| Nepotrebne izmjene | bezopasna halucinacija (`TodoStatsDto`) | `LogFileName` koji bi prepisivao izvještaje; verzija SDK-a na dva mjesta | `dueDate` koji se sudara s fiksnim satom |
| Kontekst koji je nedostajao | izvorni kod (`TodoService.cs`) | sadržaj `global.json`; SDK 9 predinstaliran na runneru | kod testa, fiksni `TimeProvider`, više runova istog commita |
| S pristupom kodu (repo/web, dodatna varijanta) | tačna linija, ispravan fix | – | tačna linija, ispravan fix, prepoznat flaky |
