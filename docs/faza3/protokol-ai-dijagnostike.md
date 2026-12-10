# Faza 3: protokol AI dijagnostike padova

## Pravila eksperimenta (da poređenje bude fer)

1. Za svaki scenarij otvara se **nova** konverzacija s AI alatom (bez historije).
2. AI dobija **isključivo sirovi log** neuspjelog koraka iz GitHub Actions (Actions → run → job `build-and-test` → ⚙ → *View raw logs*, ili cijeli log koraka koji je pao). Bez koda, bez opisa PR-a, bez objašnjenja.
3. Isti prompt za sva tri scenarija (ispod).
4. Imena grana su neutralna (`refactor/stats`, ...), jer se ime grane vidi u logu i moglo bi AI-u odati uzrok.
5. Prijedlog popravke se primjenjuje **doslovno** na granu i pušta kroz CI. Ishod se bilježi.
6. Ako prvi prijedlog ne radi, AI-u se šalje samo novi log (najviše 2 dodatna pokušaja) i to se bilježi.

## Neutralan prompt (copy-paste)

```
Evo CI loga. Šta je uzrok i kako popraviti?

<ovdje zalijepiti sirovi log>
```

## Šablon za bilježenje (jedan po scenariju)

| Stavka | Vrijednost |
|---|---|
| Scenarij | 1 – logička greška / 2 – konfiguracija okruženja / 3 – flaky test |
| PR / run | link na PR i na neuspjeli run |
| AI alat i model | npr. ChatGPT (GPT-x), Claude (model), Copilot Chat |
| Datum i vrijeme | |
| Dužina loga | broj linija |
| Stvarni korijenski uzrok | (popunjava tim) |
| Uzrok koji je AI naveo | (kratko, citat ključne rečenice) |
| Tačnost RCA (0–2) | 0 = pogrešno · 1 = djelimično (simptom ili pravo mjesto, pogrešan razlog) · 2 = tačan korijenski uzrok |
| Predloženi fix | (kratko) |
| Fix radio iz 1. pokušaja? | da / ne (broj pokušaja do zelenog CI-ja) |
| Da li je fix ispravan ili samo "utišava" test? | npr. mijenja test umjesto koda, dodaje retry, povećava timeout |
| Koji kontekst je AI-u nedostajao | npr. izvorni kod, specifikacija, ci.yml, konfiguracija |
| Halucinacije | izmišljeni fajlovi, metode, opcije |
| Vrijeme do dijagnoze | sekunde/minute |

## Uporedna tabela za izvještaj

| Kriterij | Logička greška | Konfiguracija | Flaky test |
|---|---|---|---|
| Tačnost RCA (0–2) | | | |
| Fix iz 1. pokušaja | | | |
| Broj pokušaja do zelenog | | | |
| Nedostajući kontekst | | | |
| Halucinacije (da/ne) | | | |
