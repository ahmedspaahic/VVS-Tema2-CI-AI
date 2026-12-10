# Dizajn black-box API testova

Tehnike (Predavanje 9): **klase ekvivalencije (equivalence partitioning, EC)** i **analiza graničnih vrijednosti (boundary value analysis, BVA)**. Za BVA koristimo vrijednosti na granici i neposredno izvan nje (dvije vrijednosti po granici), a unit testovi validatora dodaju i vrijednost neposredno unutar granice (4, 49), čime je za naslov pokrivena BVA s tri vrijednosti.

## Klase ekvivalencije

| Ulaz | Validne klase | Nevalidne klase |
|---|---|---|
| `title` (dužina nakon trim-a) | EC1: 3 ≤ dužina ≤ 50 | EC2: dužina < 3 · EC3: dužina > 50 · EC4: nedostaje / prazan / samo razmaci |
| `priority` | EC5: 1 ≤ p ≤ 5 | EC6: p < 1 · EC7: p > 5 · EC8: nedostaje |
| `dueDate` | EC9: nije poslan · EC10: ≥ danas | EC11: < danas |
| Tijelo zahtjeva | EC12: ispravan JSON | EC13: neispravan JSON |
| Broj aktivnih zadataka | EC14: < limit | EC15: = limit |
| `id` u ruti | EC16: postoji | EC17: ne postoji |
| Stanje zadatka (za complete) | EC18: aktivan | EC19: već završen |

## Granične vrijednosti

| Ulaz | Granica | Test vrijednosti |
|---|---|---|
| `title` | 3 i 50 | 2, **3**, 50, **51** (API) · 2, 3, 4, 49, 50, 51 (unit) |
| `priority` | 1 i 5 | 0, **1**, **5**, 6 |
| `dueDate` | danas (10. 1. 2027. u testovima, fiksni sat) | jučer, **danas**, sutra (unit) |
| Limit aktivnih | MaxActiveItems = 2 u testu | 3. zahtjev kad postoje 2 aktivna |

## Tabela test slučajeva (API testovi, `tests/TodoApi.ApiTests/TodoApiTests.cs`)

| ID | Ulaz / preduslov | Očekivani rezultat | Tehnika (klasa) |
|---|---|---|---|
| TC01 | POST `title="Napisati izvjestaj"`, `priority=3` | 201, `Location: /api/todos/{id}`, tijelo s istim podacima, `isCompleted=false` | EC1, EC5, EC9 |
| TC02 | POST naslov od 3 znaka | 201 | BVA (donja granica, EC1) |
| TC03 | POST naslov od 50 znakova | 201 | BVA (gornja granica, EC1) |
| TC04 | POST `priority=1` | 201 | BVA (donja granica, EC5) |
| TC05 | POST `priority=5` | 201 | BVA (gornja granica, EC5) |
| TC06 | POST `dueDate` = danas | 201 | BVA (granica, EC10) |
| TC07 | POST naslov od 2 znaka | 400, `errors.title` | BVA, EC2 |
| TC08 | POST naslov od 51 znak | 400, `errors.title` | BVA, EC3 |
| TC09 | POST bez `title` | 400, `errors.title` | EC4 |
| TC10 | POST `priority=0` | 400, `errors.priority` | BVA, EC6 |
| TC11 | POST `priority=6` | 400, `errors.priority` | BVA, EC7 |
| TC12 | POST `dueDate` = jučer | 400, `errors.dueDate` | BVA, EC11 |
| TC13 | POST neispravan JSON | 400 | EC13 |
| TC14 | Limit = 2, postoje 2 aktivna, POST treći | 409 | BVA, EC15 |
| TC15 | GET postojećeg `id` | 200, isti zadatak | EC16 |
| TC16 | GET `id=999` | 404 | EC17 |
| TC17 | PATCH complete aktivnog | 200, `isCompleted=true`, `completedAt` = trenutno vrijeme | EC16, EC18 |
| TC18 | PATCH complete već završenog | 409 | EC19 |
| TC19 | PATCH complete `id=999` | 404 | EC17 |
| TC20 | 1 završen + 1 aktivan, GET `?completed=true` | 200, samo završeni | filter (EC) |
| TC21 | 3 zadatka, 1 završen, GET stats | `total=3, completed=1, active=2, completionRate=33.3` | kalkulacija (zaokruživanje) |
| TC22 | 4 zadatka s nasumičnim validnim podacima (dodat u Fazi 3, scenarij flaky testa) | 201 za svaki | nasumični podaci iz EC1 i EC5 |

Ukupno **22 API test slučaja** (specifikacija traži min. 10) i **19 unit test metoda** (30 izvršenja zbog parametrizovanih `[Theory]` testova; specifikacija traži min. 5).

## Napomena o "black-box" pristupu

API testovi ne koriste interne klase aplikacije: šalju HTTP zahtjeve i provjeravaju status, zaglavlja i JSON. Jedina dva zahvata u okruženje su fiksni sat (da "danas" bude poznat) i vrijednost limita u konfiguraciji. To je kontrola **testnog okruženja**, ne uvid u logiku, pa je i dalje black-box test. U izvještaju to treba navesti.
