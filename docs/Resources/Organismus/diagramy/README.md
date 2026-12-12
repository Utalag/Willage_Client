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
  podle X8; kontrola shody ověřuje i tabulku přechodů v `ActivityCatalog`
  a kroky v kódu činností. Navazující grafy (lov, přehled chování)
  přijdou s řezy 4 až 6.
- `generuj_diagramy.py` — offline generátor grafů v Pythonu.
  Použití: `python3 generuj_diagramy.py`
- `kontrola_shody.py` — automatická kontrola shody grafu s X8 a kódem.
  Použití: `python3 kontrola_shody.py` (neshoda končí kódem 1 a znamená
  nehotový řez).
