# Funkcionalna specifikacija – To-Do API (SUT)

Ovo je specifikacija na osnovu koje su dizajnirani black-box testovi. API testovi provjeravaju samo ono što piše ovdje (ulaz → izlaz preko HTTP-a), bez oslanjanja na kod.

## Resurs `TodoItem`

| Polje | Tip | Napomena |
|---|---|---|
| `id` | int | Dodjeljuje server, počinje od 1, raste za 1 |
| `title` | string | Obavezno; nakon uklanjanja razmaka s krajeva (trim) dužina **3–50** znakova |
| `priority` | int | Obavezno; cijeli broj **1–5** |
| `dueDate` | date (`YYYY-MM-DD`) | Opcionalno; ne smije biti prije današnjeg datuma (UTC). Danas je dozvoljeno |
| `isCompleted` | bool | `false` pri kreiranju |
| `createdAt` | datetime | Trenutak kreiranja (UTC) |
| `completedAt` | datetime? | Trenutak završetka, `null` dok nije završen |

Poslovno pravilo: istovremeno može postojati najviše **`Todo:MaxActiveItems`** aktivnih (nezavršenih) zadataka. Vrijednost se zadaje u konfiguraciji (podrazumijevano 100, dozvoljeno 1–1000). Neispravna konfiguracija sprječava pokretanje aplikacije.

## Endpointi

| Metoda i ruta | Opis | Odgovori |
|---|---|---|
| `GET /api/todos?completed=true\|false` | Lista zadataka, opcionalni filter | 200 |
| `GET /api/todos/{id}` | Jedan zadatak | 200, 404 ako ne postoji |
| `POST /api/todos` | Kreiranje (`title`, `priority`, `dueDate?`) | 201 + `Location`, 400 (validacija ili neispravan JSON, tijelo `errors.{polje}`), 409 ako je dostignut limit aktivnih |
| `PATCH /api/todos/{id}/complete` | Označi kao završen | 200, 404 ako ne postoji, 409 ako je već završen |
| `GET /api/todos/stats` | Statistika | 200: `total`, `completed`, `active`, `completionRate` |

`completionRate` = završeni / ukupno × 100, zaokruženo na jednu decimalu; 0 ako nema zadataka.
