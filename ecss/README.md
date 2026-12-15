# ECSS

Rozcestník oblasti ECSS: samostatný projekt ve Willage pro konfiguraci
organismů. ECSS má vlastní složku v kořeni repa vedle `geo/` a
`organismus/` (rozhodnutí Jana, 2026-12-15). Kořenový rozcestník je
[../README.md](../README.md), pravidla úklidu jsou v
[../docs/UKLID_REPA.md](../docs/UKLID_REPA.md).

## Co ECSS je

Převodník pro konfiguraci organismů: nahrají se hodnoty organismu
v přirozených jednotkách, převodník je univerzálně oskóruje na škálách
0 až 1000 a výsledek se transformuje do hodnot pro Willage nebo jiný
systém. Organismy se tím organicky začlení do kategorií a hodnotových
rozsahů a lze určit, kdo je na jaké škále v jakých parametrech lepší nebo
vyspělejší. Cílem je eliminovat nelogické lapsy v hodnotách druhů.

Převodník dává výchozí hodnotu z logického základu. Herní doladění se
ukládá jako evidovaná odchylka nad výchozí hodnotou s důvodem, ne jako
přepis výsledku.

ECSS se staví univerzálně bez závazného mapování na stupně. Stupně smí být
jen nezávazná hrubá kategorizace a orientační náhled pro porovnání
s hodnotami z pravidel Dračího doupě. První sada katalogu je 10 zástupců
zvěře, průměrný člověk a 9 top zástupců, referenčních specialistů
pro strop 800, v hlavním katalogu prototypu. Pohyb se dělí na pohyb
po zemi, let a plavání
jako tři samostatné vlastnosti, příkladem je vydra, která plave i chodí
po zemi a v každém prostředí jinak. Inteligence se dělí do deseti
dílčích parametrů od vnímání a paměti po sociální komunikaci, vztahy,
hloubku uvažování a používání nástrojů, souhrn se dopočítává agregací.
Skóre 430 průměrného člověka je celkový průměr souhrnné Inteligence
z deseti dílčích parametrů, ne 430 v každém parametru. Lidský strop
souhrnu, trénovaný a geniální jedinec, odpovídá stupni 18
v nezávazném náhledu.

## Stav

- [PLAN_ECSS_REZ1.md](PLAN_ECSS_REZ1.md): návrh prvního řezu k rozhodnutí
  Jana. Katalog entit, normalizace, agregace, adaptér do Organismu,
  inventura již definovaných parametrů Organismu, odchylky, validace,
  generování presetů a nezávazný náhled stupňů. Kód se bez Janova pokynu nespouští.
- Východiskem je koncept ECSS v1.0, který Jan řešil s GPT. Koncept je
  koncepční specifikace, číselné příklady v něm jsou kalibrační a herní
  návrhy. Nic z konceptu není rozhodnuté v repu, dokud to Jan neschválí,
  kromě umístění ECSS do vlastní složky a cíle převodníku.

## Plánované rozložení

Podle návrhu prvního řezu, zatím nevytvořené:

- `model/`: definice vlastností, dílčích metrik, kotev a agregačních
  pravidel jako verzovaná data.
- `katalog/`: entity katalogu, surové hodnoty s proveniencí.
- `odchylky/`: herní odchylky nad výchozími hodnotami.
- `generovano/`: generovaný přehled škál a kategorií. Negeneruje se ručně.
- Kód v `cs/`: `Willage.Ecss` jako jádro převodníku bez závislosti na
  Organismu, `Willage.Ecss.Willage` jako adaptér a generátor presetů,
  `Willage.Ecss.Tests` jako testy.

GEO a Organismus se drží zvlášť a ECSS je další samostatná oblast.
Společná data všech projektů zůstávají v [../sdilene](../sdilene), katalog
ECSS tam nepatří, vlastní ho oblast ECSS a čte se přes adaptéry.
