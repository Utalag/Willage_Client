# Námět: debug harness organismu (graf ve stylu n8n)

Stav: námět Jana 12. 12. 2026, nic rozhodnutého. Větev `debug-harness`
nad mainem po merge řezu 3A. Určeno jen pro debug režim, ne do ostrého
provozu a ne jako součást herního buildu.

## Co to má být

Interaktivní graf ve stylu n8n pro ladění chování organismu. Karty
propojené hranami podle toku dat, viditelná konfigurace organismu
a vypočtené stavy, možnost interaktivně zasahovat do vstupů
a konfigurace a ručně krokovat tiky.

Cíl: vidět na jednom místě, proč organismus v daném tiku udělal to,
co udělal, a co se stane, když se změní vstup nebo parametr.
Doplňuje tříproudové logování z řezu 1 (rozhodnutí, přechody
workflow, události), nenahrazuje ho.

## Karty a hrany

Karty odpovídají modulům a krokům, hrany toku dat mezi nimi:

- Potřeby (M03): hlad, žízeň, únava, bezpečnost, sociální kontakt;
  hodnoty a síly potřeb.
- Vnímání (M04): vnímané entity, Detected, vzdálenosti.
- Rozhodování (M06): kandidáti se skóre, cenou a důvody vyřazení,
  vrstva L1/L2/L3, závazek, odložený záměr.
- Workflow: aktivní krok, tabulka přechodů X8, Progress.
- Provádění (činnosti): StepActivity, výsledek kroku, klíče
  `action_outcome`, `action_arrived`, `action_elapsed_ticks`.
- Pohyb: režim, cíl, poloha, rychlost.

Aktivní karta a hrana se při tiku zvýrazní, takže je vidět cesta
rozhodnutí. U každé karty její vstupy a výstupy v aktuálním tiku.

## Konfigurace a zásahy

- Panel konfigurace organismu: činnosti z katalogu, složky ceny
  a váhy ceny, `half_distance`, bezpečné vzdálenosti útěku,
  parametry potřeb, konfigurace provádění. Konfigurace je data
  (zásady API), takže ji harness jen zobrazuje a edituje.
- Posuvníky na vstupy: hlad, žízeň, únava, vzdálenost kořisti,
  zdroje a hrozby, případně další vstupy světa.
- Změna posuvníku nebo konfigurace přepočítá dotčený bod hned,
  bez posunu času (například kandidáty a skóre při nové síle
  potřeby). Změna, která vyžaduje novou kompozici organismu,
  se projeví po resetu; harness to musí říct nahlas.
- Ruční krokování tiků: +1, +10, +100, reset na výchozí stav.
  Simulace je deterministická, stejný vstup dá stejný průběh.
- Presety jako testovací stavy s popisem, co který ukazuje
  (například SCN.07 jelen s potřebami a útěk, hranice Hunt proti
  Idle, vynucený Rest). Preset nese konfiguraci, vstupy a počet
  tiků, aby šel průběh zopakovat.

## Kde běží výpočet

Požadavek: jeden zdroj pravdy. Vzorce se nepřepisují do
JavaScriptu, jinak se harness dřív nebo později rozejde s kódem.

Varianty k rozhodnutí:

1. Debug harness v C#: malý konzolový program nad
   `Willage.Organism`, který drží organismus, přijímá příkazy
   (krok, změna vstupu, změna konfigurace, reset, preset)
   a vrací stav jako JSON. Stránka grafu je tenký klient.
   Nejjednodušší, čistě debug nástroj mimo herní build.
2. WebAssembly: organismus zkompilovaný do prohlížeče, graf
   běží bez serveru a šel by vložit i do prostoru Willage.
   Větší práce s buildem, stejný kód.
3. Přehrávání logu: graf jen přehrává záznam tříproudového
   logování ze scénáře. Nejlevnější, ale bez interaktivních
   zásahů do vstupů a konfigurace; nestačí zadání.

Doporučení námětu: začít variantou 1 nad SCN.07 po merge řezu 3B,
kdy je strana jelena kompletní (Eat, Drink, Rest, Escape).
Variantu 2 zvážit, až bude harness užitečný a bude chtít do
prostoru.

## Hranice

- Jen debug: žádná závislost herního kódu na harnessu, harness
  závisí na organismu, ne naopak. Žádné nové veřejné API
  organismu jen kvůli harnessu bez rozhodnutí Jana; přednostně
  stávající kontrakty, log a ExportState/ImportState.
- Stav se čte přes existující rozhraní a log, ne přes reflexi
  do vnitřností modulů.
- Pracovní hodnoty a presety jsou označené jako pracovní,
  nic z harnessu se nestává rozhodnutým chováním modelu.

## Otevřené body

- Varianta běhu výpočtu (harness v C# proti WASM).
- Rozsah prvního prototypu: jeden organismus (jelen) proti
  více entitám a výběru entity.
- Které vstupy světa jdou posuvníky a které jen presety
  (poloha hrozby, zdroje, terén).
- Zda má harness umět uložit a načíst průběh (preset plus
  zásahy) jako reprodukovatelný záznam pro audit.
