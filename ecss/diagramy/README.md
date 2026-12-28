# Diagramy ECSS

Ruční zdroje diagramů datového modelu ECSS, negenerují se:
[datovy-model-zavislosti.mmd](datovy-model-zavislosti.mmd),
[anatomie-objektova.mmd](anatomie-objektova.mmd),
[hlava.mmd](hlava.mmd) a
[anatomie-hloubka.mmd](anatomie-hloubka.mmd) a
[oblasti-datoveho-modelu.mmd](oblasti-datoveho-modelu.mmd), dokument je
[../DATOVY_MODEL_ECSS.md](../DATOVY_MODEL_ECSS.md). Diagram anatomie
do hloubky patří k sekci 2.10 datového modelu: oblasti těla, sdílené
moduly, dopočty a herní datový balíček podle potřeby hry. Diagram
oblastí patří k sekci 2.11: anatomie, fyzické metriky, intelekt
a inteligence, sociální chování, osobnost, převzaté potřeby
a speciální schopnosti jako modifikátory hodnot.

## Diagram anatomie

Mermaid diagram anatomie s dopočtenými parametry je v souboru
[anatomie.mmd](anatomie.mmd). Generuje ho nástroj
[generuj_anatomii.py](generuj_anatomii.py) z katalogu
`ecss/katalog/*.json` a modelu `ecss/model/model.json`, ručně se
výstupy neupravují:

    python3 ecss/diagramy/generuj_anatomii.py

Anatomie je po migraci N1 vnořená: objekty těla se skupinou
a variantou, například hlava, trup a končetina ve variantě ruka,
nesou entity uvnitř, například oči, uši a ústa v hlavě. Počet
entity je na jeden objekt, celkový počet v těle je dopočet, takže
hydra má oči dopočtem a ztráta hlavy odebere její entity. Profil
nese typ úchopu a deklarovaný počet částí schopných úchopu. Volné
části se neukládají, dopočítávají se jako minimum z deklarovaného
počtu a součtu nositelů úchopu bez funkce pohybu přes objekty
i entity podle R2-27, shodně s `EcssAnatomy.FreePartCount`
v jádru ECSS. Hodnoty profilů jsou pracovní odhad (`estimated`,
R2-18), trup a varianta ocasu jsou pracovní hodnoty podle D5
k doladění a jelení parohy jsou oprava dat z migrace N1.

## Dopočtené parametry

| Entita | Úchop | Deklarováno | Volné části | Objektů celkem (záznamů) | Entit celkem | Pohyb | Úchop | Útok | Smysl | Obrana | Vitální objekty | Smyslové orgány | Sprint délek těla/s | Lapsy |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|
| průměrný člověk | plny | 2 | 2 | 6 (4) | 5 | 2 | 2 | 5 | 6 | 1 | 2 | 5 | 2,6 | žádné |
| člověk, lidský strop | plny | 2 | 2 | 6 (4) | 5 | 2 | 2 | 5 | 6 | 1 | 2 | 5 | 2,6 | žádné |
| vlk obecný | castecny | 1 | 1 | 7 (4) | 5 | 4 | 1 | 5 | 5 | 1 | 2 | 5 | 9,5 | žádné |
| jelen evropský | zadny | 0 | 0 | 7 (4) | 7 | 4 | 0 | 6 | 6 | 3 | 2 | 5 | 6,6 | žádné |
| zajíc polní | zadny | 0 | 0 | 7 (4) | 5 | 4 | 0 | 4 | 6 | 1 | 2 | 5 | 24 | žádné |

Lapsy anatomie proti rozměrům se počítají podle pracovního pravidla
z plánu řezu 2 přesunutého na entity a objekty: úchop bez nositele
s funkcí uchop, lichý počet párové entity oci a usi nebo párového
objektu koncetina, kridlo a ploutev podle varianty, více úst než
hlav, jediný nositel pohybu při rychlosti po zemi, sprint nad
30 délek těla za sekundu, křídla při hmotnosti nad 30 kg a profil
bez trupu podle D7. Prahy jsou pracovní návrh, katalog žádný laps
nehlásí.
