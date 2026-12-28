# Diagramy organismu

Mermaid grafy přímo v repu (rozhodnuto Janem 2026-12-11). Zdroj pravdy pro
stavy a přechody je specifikace X8 v `../KONCEPT_ORGANISMU.md` a kód M06;
graf je pohled, ne zdroj. Vygenerované `.mmd` se ručně neupravují, oprava
patří do zdroje a do dat generátoru.

- `m06-kostra-rozhodovani.mmd` — graf rozhodování po řezu 2: vrstvy
  L1, L2, L3, kadence a okamžitý přepočet, přerušení a odložený záměr,
  sestavování kandidátů v M06, přípustnost, skóre s odečtenou cenou,
  závazek a hystereze.
- `m06-workflow-jelen.mmd` — graf workflow strany jelena po řezu 3:
  WF.Escape, WF.Rest, WF.Idle, WF.Eat a WF.Drink se stavy a TR přechody
  podle X8.
- `m06-workflow-vlk.mmd` — graf workflow strany vlka po řezu 4: v1 kroky
  WF.Hunt a přechody tabulky katalogu včetně TR.Hunt.79/80 (výpad →
  stíhání a výpad → vzdání, R4-05). Rozhodovací kroky jsou kosočtverce,
  konce kulaté. Zpětné hrany tichých smyček TR.Hunt.40 (ztrata → plížení),
  TR.Hunt.73 (hledani_konec → hledání) a TR.Hunt.64 (vz_cas → stíhání)
  jsou v grafu i v tabulce katalogu, ale v logu se nezapisují: řetěz
  rozhodovacích kroků, který se vrátí do téhož krokového stavu, se
  vyhodnotí čistě bez zalogovaného přechodu (plán řezu 4, sekce 5.1),
  takže v logu jednoho honu je řádově desítka přechodů místo tisíců.
  Jejich provedení kryje jednotkový test čistého vyhodnocení, ne log.
  Navazující graf přehledu chování přijde s řezy 5 až 6.
- Diagramy datového modelu ECSS (`datovy-model-zavislosti.mmd`
  a `anatomie-objektova.mmd`) leží v `../../ecss/diagramy/` u dokumentu
  `../../ecss/DATOVY_MODEL_ECSS.md`.
- `generuj_diagramy.py` — offline generátor grafů v Pythonu.
  Použití: `python3 generuj_diagramy.py`
- `kontrola_shody.py` — automatická kontrola shody grafů s X8, tabulkou
  přechodů v `ActivityCatalog` (proti sjednocení grafů jelena a vlka,
  včetně směru každého přechodu) a kroky v kódu činností.
  Použití: `python3 kontrola_shody.py` (neshoda končí kódem 1 a znamená
  nehotový řez). Kontrola nemá žádnou výjimku; řádky TR.Hunt.79/80 jsou
  od řezu 4B v X8 (DEV.131), takže reálná data musí projít bez chyby.
  Negativní test kontroly: `python3 kontrola_shody.py --self-test`
  na kopiích dat ověří, že kontrola záměrnou neshodu v grafu jelena
  i vlka, v katalogu, v X8 (včetně chybějícího řádku TR.Hunt.79 a od řezu 5 TR.Feed.02, 15 mutací) a v kódu
  činností odhalí, a že reálná data procházejí bez chyby.
