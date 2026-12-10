# Quality Gate: ruleset `main-quality-gate` za `main`

Cilj: GitHub ne dozvoljava merge u `main` ako CI job `build-and-test` nije prošao.

> Na besplatnom GitHub planu pravila zaštite grane primjenjuju se samo na **javnim** repozitorijima. Zato je ovaj repo javan.

## Šta je podešeno

Korišten je **GitHub Ruleset** (Settings → Rules → Rulesets), novija verzija Branch Protection mehanizma. Klasična forma "Add branch protection rule" je pri spremanju vraćala grešku 500 na strani GitHuba, a ruleset daje isti efekat.

| Postavka | Vrijednost |
|---|---|
| Ime | `main-quality-gate` |
| Enforcement status | Active |
| Target | Default branch (`main`) |
| Bypass list | prazna (ni vlasnik repoa ne može zaobići pravilo) |
| Restrict deletions | uključeno |
| Block force pushes | uključeno |
| Require a pull request before merging | uključeno |
| Require status checks to pass | uključeno, obavezan check `build-and-test` |

## Kako ponoviti

1. Neka se workflow izvrši bar jednom (npr. push na `main`), jer GitHub nudi status check tek kad ga je jednom vidio.
2. Settings → Rules → **Rulesets** → **New branch ruleset**.
3. Ime `main-quality-gate`, Enforcement status **Active**, target **Include default branch**.
4. Uključi pravila iz tabele iznad; kod *Require status checks to pass* dodaj check `build-and-test` (ime joba iz `.github/workflows/ci.yml`).
5. **Create**.

## Dokaz

- PR #1–#3: dok je `build-and-test` crven, dugme **Merge pull request** je onemogućeno ("Merging is blocked").
- Screenshotovi blokiranog PR-a i postavki rulesa su u izvještaju (`docs/izvjestaj/`, Slike 1 i 2).
