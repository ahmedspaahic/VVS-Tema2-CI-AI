# Quality Gate: Branch Protection za `main`

Cilj: GitHub ne dozvoljava merge u `main` ako CI job `build-and-test` nije prošao.

> Na besplatnom GitHub planu ova pravila se primjenjuju samo na **javnim** repozitorijima. Za privatni repo treba GitHub Pro / Team.

## Koraci

1. Prvo neka se workflow izvrši bar jednom (npr. push na `main`). GitHub nudi status check u listi tek kad ga je jednom vidio.
2. Repo → **Settings** → **Branches** → **Add branch protection rule** (ili **Add classic branch protection rule**).
3. **Branch name pattern:** `main`
4. Uključi **Require a pull request before merging**.
   - Za rad u timu može ostati `Require approvals: 1`; za demo može biti isključeno.
5. Uključi **Require status checks to pass before merging**.
   - Uključi **Require branches to be up to date before merging**.
   - U polje za pretragu upiši `build-and-test` i odaberi ga (to je ime joba iz `.github/workflows/ci.yml`).
6. Uključi **Do not allow bypassing the above settings**, da ni administrator ne može zaobići pravilo (inače vlasnik repoa vidi "Merge without waiting for requirements").
7. **Create** / **Save changes**.

Alternativa (novije sučelje): Settings → Rules → **Rulesets** → New branch ruleset, target `main`, uključiti *Require a pull request* i *Require status checks to pass* sa checkom `build-and-test`. Efekat je isti.

## Provjera (dokaz za izvještaj)

1. Otvori PR koji ruši test.
2. Na dnu PR-a mora pisati "Some checks were not successful" i dugme **Merge pull request** mora biti onemogućeno ("Merging is blocked").
3. Screenshot te poruke + screenshot postavki pravila idu u izvještaj.
