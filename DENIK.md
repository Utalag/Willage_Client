# Deník vývoje Willage (klient / terén)

Deník má tři bloky: **A. Použité směry**, **B. Zamítnuté směry** a **C. Návrhy optimalizací**. Všechny jsou členěné do stejných skupin podle toho, čeho se týkají. Optimalizační poznámky k hotovým směrům se píšou přímo k položce (Výkon / Optimalizace), nevyzkoušené návrhy do bloku C.
Každá položka obsahuje: **Směr** · **Zlepšení** · **Komplikace** · případně **Rozhodnutí** / **Další krok** a datum.
Stav u použitých směrů: ✅ rozhodnuto Janem · 🧪 ve zkoušce (zatím bez rozhodnutí).
Zdroje se uvádějí jen jako značky [n] podle `ZDROJE.md` dané studie.

Skupiny: 1 Prototyp a buildy · 2 Terén a tvar · 3 Rozlišení bloku · 4 Skála · 5 Tráva a vegetace · 6 Vzhled a textury · 7 Výkon

---

# A. Použité směry

## 1 Prototyp a buildy

### ✅ Hratelný prototyp ostrova v Godotu 4.7.2 (2026-11-17, noc · `godot-prototyp/`)
- **Směr:** krychlové buňky 1 × 1 × 0,5, blok 16 × 16 × 64, generátor typ + seed (FastNoiseLite), ortografická izometrická kamera.
- **Zlepšení:** vkládání bloků (zrcadlení, rotace, posun, strany), vegetace veg-v2, cesty A* (rampy, schody), kopání s inventářem, stavby z Blenderu, video demo.
- **Komplikace:** v exportu chyběly .glb a textury (opraveno přes `importer="keep"`).

### ✅ Buildy pro Windows a Linux (2026-11-17, noc · `build/`)
- **Zlepšení:** Jan si může prototyp pustit sám.
- **Komplikace:** Windows zip měl přes 25 MB, proto byl poslán jako 7z ve dvou částech; Windows build se na boxu nedá otestovat.

### ✅ Ladicí okno s posuvníky jako samostatný doplněk, na žádost Jana (2026-11-17 15:30 · `godot-prototyp/addons/dev_tuning/`, shot `34_ladici_okno.png`)
- **Směr:** Jan: „Připrav ladící okno pro ladění. S posuvníky.“ a „samostatný modul, který nepůjde do finální hry“. Parametry jsou Resource s `@export` (`TunableParams`). Hra je jen zapíše do registru `ParamRegistry` a o okně neví. Doplněk se načte jen s `-- --dev`, a jen když složka existuje.
- **Zlepšení:** F1 otevře okno se záložkami Povrch a Tráva a sbalitelnými sekcemi. Posuvníky mají české popisky. Uniformy se mění hned, parametry s přestavbou (⟳) se přestaví 0,4 s po poslední změně nebo tlačítkem Aplikovat. Má Reset na výchozí, Uložit a Načíst předvolbu (`user://presety/*.tres`). Ukazuje FPS, ms snímku, instance vegetace a trojúhelníky. Export složku vylučuje. Hra bez složky běží beze změny (ověřeno).
- **Komplikace:** objekty a lambdy uložené v `Engine` meta nebo ve statickém slovníku shazovaly Godot při ukončení. Registr proto drží jen slabé odkazy a v meta je jen cesta ke skriptu.

### 🧪 Prototyp rozdělený na uzly scény místo monolitu `main.gd`, na žádost Jana (2026-11-18 01:00 · `godot-prototyp/`, větev `refaktor-uzly`, shot `44_editor_uzly.png`)
- **Směr:** Jan: „vše vidím jen v kódu, ale nejsou tu žádné uzly“ a „hrozný monolit“. `main.tscn` má teď skutečné uzly, každý s vlastním skriptem: World (WorldEnvironment + Sun), Island (`@tool`), CameraRig (+ Camera3D), Placement, Buildings, Roads, Digging, WaterFlow, UI, DevPanel. Logika se jen přesunula, nepřepisovala. Uzly se propojují přes exportované `NodePath` a signály `hint_changed` a `cell_inspected`. Dema a měření jsou ve scéně `demo.tscn` (`scripts/demo/`). Přepínače `--demo`, `--*-shots`, `--*-bench`, `--res-test` a `--export-vectors` fungují dál, protože `main.tscn` na `demo.tscn` sám přesměruje.
- **Zlepšení:** `main.gd` se zmenšil z 1 326 řádků a 66 funkcí na 170 řádků a 8 funkcí, ostatní skripty uzlů mají 12–238 řádků. Island se v editoru vykreslí ve 3D pohledu (4 bloky za ~1,7 s). V Inspectoru jde zvolit generátor, startovní sloty, typy a seedy, náhled vypnout a přegenerovat. Kamera hry se dá zobrazit přes Preview.
- **Ověření:** demo s `--fixed-fps 30` vyšlo před i po refaktoru stejně: 9 z 27 snímků je pixelově shodných a u zbylých 18 se liší jen popisek časů „generování … ms · mesh … ms“ v panelu (nejvýš 0,04 % pixelů). Vektory včetně `delta_sample.json` jsou bajtově shodné. Výpisy demo, SELFTEST, validátorů a determinismu jsou stejné až na ms. Headless editor s čistou `.godot` proběhl bez chyb.
- **Komplikace:** aby šel ostrov generovat v editoru, mají knihovní skripty generátoru a vykreslení (`block*`, `mesher`, `mat`, `veg*`, `grass*`, `gen3/*`, `surface/*` …) nahoře `@tool`. U kopií z lozika-studie je to jediný rozdíl. Spuštění přes přesměrování (`-- --demo` bez scény) přidá pár snímků, takže animované shadery (mlha, vítr, voda) jsou v jiné fázi. Proto `shoot.sh` volá `res://demo.tscn` přímo.
- **Další krok:** Jan otestuje v editoru a rozhodne o sloučení větve `refaktor-uzly` do main.

## 2 Terén a tvar

### ✅ Relief v2.2: terasy (2026-11-17, noc)
- **Směr:** stupňovitý výškový profil + makro šum + detailní šum, podle videa JohnBrx (ez68sFkO6Qo).
- **Zlepšení:** hory a kopce už nejsou kopečky.
- **Komplikace:** při jemném rozlišení se strmé přechody teras rozpadají na drobné travnaté schůdky (návrh: strmé buňky převést na skálu).

### ✅ Posun výšky bloku o ±1 až 4 vrstvy (2026-11-17 13:02, rozhodnutí Jana)
- Celková výška bloku zůstává vždy 64 vrstev.
- Při posunu nahoru se dole přidají vrstvy dogenerované ze seedu a nahoře ubude vzduch.
- Při posunu dolů se spodní vrstvy odeberou a nahoře se doplní vzduch.
- Přínos: odpovídá tomu, jak už to dělá klient v prototypu. Backend podle toho opraví test B07-Tv2-04.
- Otevřené: sníh přibývající postupně od lz 49 místo ostré hranice (nespěchá).

### ✅ Napojování louky, písku a vody: duální mřížka, schváleno Janem 14:04 jen pro vykreslení povrchu, skála a útesy na buňkách (2026-11-17 13:30 · `napojeni-studie/`, přístup 2)
- **Směr:** Janova větev pro napojování terénu. Zobrazovací dlaždice jsou posunuté o půl buňky a roh dlaždice leží ve středu datové buňky (Oskar Stålberg, Townscaper [1][3][4]). Materiál dlaždice se počítá ze 4 rohů (marching squares) a výška se mezi středy buněk interpoluje. Data zůstávají celé buňky a vrstvy. Srovnáno s klasickou mřížkou na stejných 2 × 2 vzorcích 10 × 10 × 4 (louka, píščina, voda, pobřeží) se stejnými pohledy kamery.
- **Zlepšení:** pobřeží a okraje louky jsou plynulé křivky, vnitřní i vnější rohy jsou stejně kulaté. Mezi loukou a vodou sama vznikne pláž se svahem. Na hranicích vzorků nejsou švy: dlaždice čte 1 řadu buněk od souseda [22][23].
- **Komplikace:** osamělá buňka (tráva v písku, vršek ostrůvku) se zmenší na skvrnu a ztratí výšku. Velký výškový rozdíl dělá svah místo útesu. Výběr buňky pro kopání musí ukazovat datovou buňku. Mesh 4 vzorků trvá v GDScriptu 244 ms a má 13 440 trojúhelníků (s dělením 2 jen 68 ms a 3 520 trojúhelníků), přístup 1 má 5 ms a 1 736 trojúhelníků.
- **Další krok:** Jan vybírá. Doporučuji duální mřížku pro povrch louky, písku a vody, ale útesy a skálu nechat na buňkách (rozdíl do 2 vrstev = svah, víc = stěna). Splat počítat v shaderu.

### 🧪 Doplňky břehu: pěna, vlnky, mokrý písek, řídnutí trávy (2026-11-17 13:30 · `napojeni-studie/`)
- **Směr:** vzdálenostní pole k vodě z výškové mapy (chamfer) místo hloubkového bufferu [15][16]. Z pole vzniká pevný pás pěny, vlnky postupující k břehu a mokrý písek do 0,9 buňky a 0,35 m nad hladinou [18][19]. Tráva C v pásu 1,2 buňky od okraje louky řídne až na 15 %, je nižší a sušší [21].
- **Zlepšení:** funguje nad oběma přístupy a vykreslování to nezpomalí měřitelně (pole stojí asi 105 ms při stavbě).
- **Komplikace:** u klasické mřížky pěna kopíruje zuby po buňkách. Mokrý písek je nenápadný.
- **Pravidlo studie:** dorovnání stran nesmí zaplavit souš ani vysušit dno (souš je vždy nad hladinou, dno pod ní).

### ❌→B Samostatné buňky v duální mřížce: hybrid s kvádry (Jan 14:55: necháváme současnou duální mřížku, viz B) (2026-11-17 14:41 · `napojeni-studie/`, `dual_shape=3`, shots `31_napojeni_samostatne_*`)
- **Směr:** Jan 14:20: „Jde to udělat méně agresivní ty přechody?“ (osamělá buňka se smrskne a ztratí výšku). Srovnány 4 varianty duální mřížky a klasická mřížka na stejných pohledech: současná, posun izočáry k silnějšímu materiálu, plošina se zkosením a hybrid. Hybrid kreslí prvky do 2 buněk, které nejsou níž než okolí, jako kvádry s obrysem a schody od 2 vrstev jako svislé stěny. Zbytek zůstává duální.
- **Zlepšení:** osamělá buňka trávy v písku i ostrůvek ve vodě drží celou stopu i výšku. Útesy jsou stěny podle pravidla „skála a útesy na buňkách“ a velké plochy zůstanou hladké. Nejlepší ze 4 variant.
- **Komplikace:** síť má 29 840 trojúhelníků místo 13 440 a splat stojí 1,2 s místo 0,47 s v GDScriptu. Snímek softwarově 62–64 ms místo 38–41 ms. Kvádr v hladké louce působí trochu cize, pomůže částečné zkosení `hyb_bevel`.
- **Další krok:** Jan posoudí 31_*. Záloha je plošina + zkosení, pokud chce méně oblé přechody všude.

### ✅ Louka přímo u vody: travnatý břeh + bahno + slabší pěna, schváleno Janem 14:52 (rákos bude samostatná entita ve vrstvě vegetace, ne součást přechodu – Jan 14:52) (2026-11-17 14:41 · `napojeni-studie/`, `--layout=1`, shots `33_napojeni_louka_voda_*`)
- **Směr:** Jan 14:34: louka u vody bez písku. Nové vzorky: nízká louka (plochý břeh 0,15 m), louka o 1 a 2 vrstvy výš, travnatý jazyk a ostrůvek z jedné buňky ve vodě, v obou mřížkách.
- **Zlepšení:** dno nad hladinou u louky je travnaté a strmý svah hliněný místo písku. U vody leží skvrnitý pás bahna. Rákos roste v trsech jen u louky a pěna má 30 % síly pláže. Bez úprav vypadala louka u vody jako pláž. Cena: 6–13 ms stavby, 77–91 instancí na 4 vzorky, snímek v rámci šumu.
- **Komplikace:** břeh o 2 vrstvy je v duální mřížce svah, ne stěna (tu dá hybrid). Ostrůvek z 1 buňky se bez hybridu smrskne.

### ✅ Napojení louky, písku a vody zapojené do hlavního prototypu (2026-11-17 15:30 · `godot-prototyp/scripts/surface/`, záloha `cp14-pred-napojeni-1456.tgz`, shots `34_napojeni_*`)
- **Směr:** Jan: „Připrav implementaci všech změn do hlavního prototypu“. Studie `napojeni-studie/` a `trava-studie/` zůstávají samostatné. Duální mřížka [1][4] kreslí jen měkký povrch (louka, písek, dno). Rozdíl do 2 vrstev je svah, víc je stěna z kostek. Skála, útesy, kopání, stavby a cesty zůstávají na kostkách. Písek má vzhled 1 a detail 2 s pásy 0,75 / 1,1 a `mix_tufts` 0,18. Louka u vody má břeh, bahno a pěnu 0,3. Procedurální louka je ve variantě 3. Vzdálenostní pole [15] se počítají v okně bloku + 4 sloupce od sousedů, takže na hranicích bloků nejsou švy. Parametry jsou v `SurfaceParams` (`--surface.klic=`).
- **Zlepšení:** pobřeží jezírek je plynulé a přes hranice bloků bez švu. Kostková síť bloku je dokonce o něco rychlejší (40,5 → 32,3 ms). Data, vektory, rarita i delta jsou beze změny (`vectors/` ověřeno bajt po bajtu).
- **Komplikace:**
  - Prototyp neměl vodu. Přibyla jen vykreslovací hladina: měkký sloupec pod vrstvou 30 je dno a hladina leží na 14,85 m (poměr jako 0,85 m ve studii). Voda je tak jen v blocích posunutých dolů a ve vykopaných jamách. Kopání do louky pod 30 udělá jezírko.
  - Vložení bloku trvá 434–543 ms místo 81–114 ms (přestaví se i 8 sousedů). Kopání uprostřed bloku trvá 123 ms místo 41 ms. Celek plného ostrova trvá 301 ms místo 264 ms na snímek (softwarově).
  - V řezu je duální povrch vypnutý a náhled kandidáta je jen z kostek.
  - Louka drží světlou paletu prototypu, takže procedurální tón je jemnější než ve studii.
  - Prošlapání země a stín postavičky z `meadow_ground` přeneseny nejsou.
  - Rákos zatím není (bude samostatná entita vegetace).
- **Další krok:** Jan a backend potvrdí hladinu (vrstva 30, nebo jiná / vlastní materiál vody). Pak zrychlit vkládání (viz C2, C5).

### 🧪 Voda jako data v buňkách: propustnost materiálů, toky, rybníky, zdroje a kopání u vody (2026-11-17 16:05 · `voda-studie/`, shots `35_voda_*`)
- **Směr:** Jan 15:47: „Budeme muset materiálu přidat propustnost …“, voda musí být skutečná data (ne jen obraz – v prototypu se dalo chodit po vodě a kopat pod ní), 15:51: každá buňka má svůj objem, zdroje vody jako entity bloku. Hmotový buněčný automat na datových buňkách [4][14]: v každé buňce objem vody (vzduch pojme 1, materiál svou pórovitost), tik = zdroje → pád a vsak → do stran z kopie stavu → přetlak nahoru → odpar. Materiál má 3 čísla: propustnost, pórovitost, odpor povrchu [5][6][7][8]. Zdroje `top_flow`, `hillside_spring`, `underground_pocket` ze seedu bloku [11][12]. Průchodnost podle hloubky vody (0,05 m pomalé, 0,30 m neprůchozí) a bláta [1]. 6 scénářů (10 × 10 × 4, svah 11 × 12 × 6, prameny 10 × 10 × 5).
- **Zlepšení:** rybník nad jílem pod pískem, přeliv skalní pánve, pomalý průsak vápencovou hrází (od 19:18 je vápenec nepropustný a hráz drží, viz jedna tabulka níže), louka brzdí odtok (čelo vody řada 9 vs. 11 u písku v tiku 240, písek odvede zemí 4× víc). Kopání: příkop do břehu se zaplaví, průkop jílu pod rybníkem ho vypustí do chodby (neprůchozí 46 → 0). Prokopnutá kapsa vyvěrá šachtou. Deterministické (2 běhy = stejný kontrolní součet), bilance vody se měří každý tik (chyba ≤ 1,6·10⁻⁶).
- **Komplikace:** přetlak jen o 1 buňku za tik (žádné spojené nádoby, U-trubice) [2]; voda tenčí než `film` zůstane jako kaluž; potoky nemají setrvačnost; výchozí rychlosti jsou odhad (průsak vápencem je hodně pomalý – voda pod hrází až po ~200 tikách). Blok 16 × 16 × 64 stojí 4,6–4,8 ms na tik v GDScriptu.
- **Další krok:** Jan posoudí 35_*. Otevřené: voda jako vrstva na buňku v datech backendu (návrh v README), trvalost rybníků (odpar), zdroj deště, výměna vody mezi bloky. Nic z toho zatím není v `godot-prototyp`.

### ✅ Výnos kopání: vždy 1 blok materiálu + šance na nález (2026-11-17 17:53, rozhodnutí Jana)
- **Směr:** vykopaná buňka dá vždy jeden blok svého materiálu a navíc s určitou pravděpodobností minerál, poklad apod. (tabulka nálezů podle materiálu).
- **Další krok:** tabulky nálezů podle materiálu, šance podle hloubky a blízkosti ložiska, nález ze seedu buňky (aby se nedal „přehazovat“).

### 🧪 Ložiska a žíly ore-v0 s přesným cílovým souhrnem ze serveru (2026-11-17 18:33 · `lozika-studie/`, shots `37_lozika_*`) – nahrazuje gen-v3
- **Směr:** Jan 18:22: „Vytvoříme tedy simulaci ložisek a žil.“ Algoritmus ore-v0 od Willage-backend (semínka se zásobou, tvary čočka / sloj / žíla). Jan 18:24–18:25: server při vydání bloku určí souhrn rud (základ + bonus v %), klient rozmístí **přesně** tolik buněk každé rudy. Bitová shoda C# a GDScript už není potřeba. Když semínka nestačí, běží záložní stupně: další semínka → dorůst tělesa → celá výška → uvolněný hostitel → výslovný schodek.
- **Zlepšení:** ore-v0.2 (zásoby snížené na úroveň prototypu, strop serveru 5×, pořadí od nejvzácnějšího hostitele, ložiskový jíl vlastní ID 12): Cu 17,6 a Fe 24,2 buněk na blok (prototyp 16–23 a 25), rarita jako v prototypu. Naplnění 100 % do 5× běžného cíle. Stojí 0,8–0,9 ms na blok. Tvary čitelné: měď žíly, železo shluky, jíl sloje [1][2][3][6].
- **Komplikace:** žíla jako náhodná procházka působí jako trubková mříž. Kód růstu a záložních stupňů je teď základ gen-v3.
- **Další krok:** žádný samostatný, nahrazuje ho gen-v3 (Jan 18:45).

### 🧪 Jeskyně a vodní rezervoáry cave-v0 (2026-11-17 18:33–18:46 · `lozika-studie/`, shots `38_jeskyne_*`) – nahrazuje gen-v3
- **Směr:** Jan 18:33: „Přidej do generování země i vzduch jako jeskyně a vodní rezervoáry. Seznam zemin bude obsahovat i vodu a vzduch. Voda však musí splňovat podmínky, aby neodtekla.“ Jeskyně (sál, chodba, šachta, rezervoár) s přesným počtem buněk vzduchu, voda jako vrstva u16 v pánvích pod nejnižším únikem.
- **Zlepšení:** 13 vektorů přesně, zátěž 100 % (420 bloků), simulace voda-studie 400 tiků: drift 0, odtok 0. Kopání do rezervoáru vodu správně pustí do chodby.
- **Komplikace:** vápenec má ve voda-studii propustnost 0,10, takže rezervoár ve vápenci prosakuje (řešeno žulou/čedičem a pečetěním jílem). WVB1 má dvě různé jednotky vody (0..65535 a 1/4096).
- **Další krok:** žádný samostatný, maska jeskyní a kontrola vody jsou použité v gen-v3.

### 🧪 Generování bloku gen-v3: zásobník materiálů ze serveru + vsakování vody (2026-11-17 18:45–20:05 · `lozika-studie/`, shots `39_genv3_*_v3`)
- **Směr:** Jan 18:45–18:59: server vydá seřazený zásobník (materiál, počet, tvar a parametry; binární kódování a SHA-256 dohodnuté s Willage-backend), klient položky zpracuje v daném pořadí a sám neřadí. Rudy jsou položky (fáze B zrušena 18:56). Od 19:18 varianta 2 (níže): objem pod povrchem je neurčený, hlína je vrstva u povrchu a kámen zbytek. Od 19:19 body (a)–(e) níže. Tabulky tvarů a pravidla jsou v README studie.
- **Zlepšení (v3, 20:02):** 11 vektorů a 360 zátěžových bloků přesně, validátor OK, dva běhy stejné. Čistota vrstev kamene 0,93–0,96 (prototyp STRATA 0,91–0,96; v1 0,80–0,86, v2 0,80–0,83). Tečky kamene 1–10 na blok. Rozmístění 17–29 ms (prototyp 17–21 ms, v1 36–64, v2 75–104), vsakování 3,5–8,7 ms, kontrola 4,4–6,4 ms. Vsáknutá voda je v simulaci voda-studie stabilní (přesun ≤ 0,065 objemu, odtok 0). Odmítne se 3 × poškozený blok, 7 × neplatný zásobník a 4 chyby kontroly serveru.
- **Komplikace:** při L4 dosazení (kvůli přesnému počtu bez masky) může hlína skončit hluboko (louka 404: 83 buněk > 4 pod povrchem, jinak 0–17). Odhad vody podle okraje je konzervativní a u kopce a hory přesto občas něco odteče (27–73 objemů na 15 bloků). Jednotka vody ve WVB1 (65535 vs 4096) otevřená.
- **Další krok:** backend převezme změny smlouvy (host u pocket/vein, tvar stratum, hloubka lz po sloupcích, pravidlo objemu, přidělení vody, zadržená voda). L4 v rozšiřujících se pásmech hloubky. Přeneseno do prototypu 20:14 (položka níže).

### ✅ Jedna tabulka vlastností vody pro gen-v3 i voda-studii, vápenec nepropustný (2026-11-17 19:18 rozhodnutí Jana · `sdilene/materialy_voda.json`)
- **Směr:** jediný soubor (perm, por, res, ret, `perm_leak`, `perched_depth`) čtou gen-v3, cave-v0 i voda-studie; bez něj běh hlásí chybu. Vápenec perm 0, por 0.
- **Zlepšení:** v gen-v3 nic neprosakuje do vápence (dřív simulace přesunula 19–72 objemů do vápence); cave-v0 nemusí pečetit rezervoáry ve vápenci (zátěž hora 202: 272 → 0 pečetících buněk); scénář 3 voda-studie: hráz drží (v nádrži 73,7 v tiku 400, průsak 0).
- **Komplikace:** pomalý průsak vápencovou hrází zmizel; jde vrátit přepínačem na příkazové řádce. Krasové jeskyně se dělají tvarem chamber.

### ✅ gen-v3 varianta 2: kámen dostane zbytek, hlína jen vrstva u povrchu (2026-11-17 19:18 rozhodnutí Jana)
- **Směr:** pod povrchem je neurčený objem; hlína je položka `layer` v hloubce 1–4 pod vlastním povrchem sloupce; server dá kamenům zbytek, takže Σ položek bez hostitele = V − slupka přesně (`volume_mismatch`).
- **Zlepšení (v2, 19:30, 360 bloků):** žádné tečky hlíny v kameni (≤ 1,3 na blok, v1 0–6 % hlíny jako tečky); voda se lépe vsákne na horách, protože hlína je souvislá slupka (hora 1000: 0,8 → 106 objemů).
- **Komplikace:** kámen přes BFS hromady byl pomalý (75–104 ms) a vrstvy nečisté (0,80–0,83); vyřešeno vrstvami stratum (e).

### 🧪 gen-v3 (a): voda podle nejnižšího okraje bloku, tok mezi bloky až v simulaci (2026-11-17 19:19 rozhodnutí Jana, varianta C)
- **Směr:** server dá `W = min(voda z receptu, přidělení)`, přidělení = ⌊buňky v hloubce 2..D pod nejnižším okrajem × 0,40 × podíl hlíny a písku × 0,4⌋. Každý blok je stabilní sám o sobě. Tok mezi bloky není implementovaný (jen popsaný v README): až v simulaci voda-studie po načtení sousedů.
- **Zlepšení (ablace 21 bloků):** odtok při vodě ×5 z 418,6 na 1,1 objemu na blok, při ×1 z 5,6 na 0. Vektory ×5 a ×20 bez odtoku.
- **Komplikace:** bezpečnost 0,8 odhad přestřelila (louka 404: 489 proti ~288 kapacity), proto 0,4; u kopce a hory zbývá malý odtok. Přesné by bylo spočítat kapacitu na serveru stejně jako klient (4–9 ms).

### 🧪 gen-v3 (b): zadržená voda nad jílem a v písku nad hladinou (2026-11-17 19:19)
- **Směr:** sloupec `ret` v tabulce (hlína a tráva 0,15, písek 0,05). Písek nad hladinou drží `ret`; hlína drží `ret`, je-li do 2 buněk pod ní jíl. Simulace voda-studie: voda ≤ `ret` se nehýbe.
- **Zlepšení:** 8–55 (průměr 25) objemů na blok zůstane nad hladinou, jak je u polní kapacity běžné; odtok ×1 1,5 → 0. V simulaci stabilní; bez `ret` v simulaci by stekla (louka 101: 14,8 objemu, piscina 4504: 52,4).
- **Komplikace:** voda-studie se tím mírně změnila (scénář 1: v zemi 21,7 místo 19,1, odtok 70,2 místo 73,7). Vsakování +1,6 ms, kontrola +1,2 ms.

### 🧪 gen-v3 (c): rudy i uvnitř kamene (2026-11-17 19:19)
- **Směr:** parametr `host` u pocket a vein: měď roste jen v žule, železo jen v čediči a přepíše je; hostitel musí být v zásobníku dřív, jeho výsledný počet = vydáno − rudy.
- **Zlepšení:** rudy v kameni 47 % → 63 % buněk (aspoň 4 ze 6 sousedů kámen); odtok ×1 5,3 → 0, protože rudy už neubírají propustný objem u povrchu; čistota vrstev beze změny (0,946).
- **Komplikace:** smlouva se mění (pocket má 4 parametry, vein 6) a server musí hlídat rudy ≤ hostitel.

### 🧪 gen-v3 (d): kontrola Σ počtů na serveru při vydání (2026-11-17 19:19)
- **Směr:** `check_stack` vrátí `world.summary_over_volume` (Σ > V − slupka), `summary_under_volume`, `summary_host_overflow`, `water_over_rim_allotment`.
- **Zlepšení:** všechny 4 negativní testy odmítnuty se správným kódem, platné zásobníky ve vektorech i zátěži bez chyby.

### 🧪 gen-v3 (e): rychlost: velké kameny po sloupcích, vsakování jen propustnou oblastí, kontrola v jednom průchodu (2026-11-17 19:19)
- **Směr:** tvar stratum (výška vrstvy ze šumu, přesný počet přes seřazení podle klíče), oblast vsakování = propustné buňky spojené s povrchem, kontrola jedna smyčka + BFS jen z mokrých buněk.
- **Zlepšení:** rozmístění 93,2 → 22,3 ms (ablace), čistota 0,809 → 0,946, tečky 4,4 → 2,6; vsakování 13–47 → 3,5–8,7 ms; kontrola 17–22 → 4,4–6,4 ms (zátěž v2 vs. v3).

### 🧪 gen-v3 v hlavním prototypu, výchozí generátor podzemí (2026-11-17 20:14–20:30 · `godot-prototyp/scripts/gen3/`, shots `41_genv3_proto_*`)
- **Směr:** Jan 20:14: „Aplikuje to na prototip.“ Tvar povrchu, napojení stran, posun výšky a slupka zůstávají z prototypu; prototyp vyplní sloupce bez šumových rud, zástupce serveru z toho spočítá souhrn, vydá seřazený zásobník (bajty + SHA-256) a vodu podle nejnižšího okraje, klient gen-v3-study-4 rozmístí vrstvy, jeskyně, kameny stratum, rudy v hostiteli a vodu se zadržením. Sdílená tabulka `sdilene/materialy_voda.json` (kopie v `data/` pro export). Nový materiál ložiskový jíl 12. Starý generátor zůstává `--gen=proto`. Proti studii jediný rozdíl `SOIL_COLS`: hlína, písek a jíl jen ve sloupcích, kde má prototyp nahoře půdu (holý kámen a sníh hory zůstanou bez hlíny). Volná voda z dat (jeskyně, jezírko) se kreslí průhlednými kvádry, mokrá půda tmavší; neodkrytá jeskyně se kreslí jako plná neutrální buňka a odkryje se prokopáním (povrch sloupce klesne na dno jeskyně, `Discovery` projde vzduch od oblohy). Hladina prototypu ve vrstvě 30 se u bloků gen-v3 nekreslí nad vnitřní souší, takže jáma v louce se už vizuálně nezaplaví.
- **Zlepšení:** bez filtru `SOIL_COLS` je 7/7 bloků bit po bitu stejných jako vektory studie (zásobník, materiály i voda). Validátor 40/40 samostatných bloků, 8/8 bloků ostrova (s dorovnáním stran) a 10/10 vektorů; determinismus 40/40 a dva exporty `gen_v3_vectors.json` stejné. `vectors.json` (proto) beze změny objemů, jen o materiál delší pole skóre a vah. Vložení bloku 423–596 ms proti 396–566 ms u proto (většinu stojí povrch a tráva), kopání stejně (střed 141 / 137 ms, hrana 271 / 276 ms). Snímky `41_genv3_proto_{ostrov,rez,rez_xray,jama,jeskyne_odkryta,jeskyne_odkryta_rez}.png`, srovnání `*_gen_proto.png`.
- **Komplikace:** generování bloku 42–48 ms proti 15–20 ms (navíc generátor 25,6 ms, validátor 4,5 ms, zástupce serveru 2,1 ms; povrch, vyplnění a vegetace jako dřív). Jezírko na ostrově nevzniklo (přidělení podle okraje nechá vsáknout všechno), takže snímek jezírka není. Voda se nesimuluje: po prokopání zůstane voda v otevřené jeskyni, kde byla, i když jeskyni otevře jáma z boku. Rarita se počítá z jiných počtů rud (prahy kalibrované na proto). Výpočet odkrytí 0,2 → 0,55 ms (hledání otevřených jeskyní).
- **Rozhodnutí (Jan 20:39):** voda v otevřené jeskyni vyteče simulací voda-studie (položka níže), validátor poběží vždy, rarita-v2 se překalibruje na gen-v3 (níže) a starý generátor zůstává, jak je – gen-v3 ho nejspíš nahradí („Nech to, tohle asi nahradí starý generátor“).

### 🧪 Tok vody po kopání: simulace voda-studie jen ve výřezu kolem prokopu, do ustálení (2026-11-17 20:39–21:10 · `godot-prototyp/scripts/gen3/water_flow.gd`, shots `42_tok_*`)
- **Směr:** Jan 20:39: „Ano“ – když kopání otevře jeskyni, voda vyteče simulací z voda-studie, událostně a jen místně. Kopnutí spustí tok, jen když vykopaná buňka nebo její 6 sousedů má pohyblivou vodu (nad zadržením `ret`, nebo volnou ve vzduchu). Výřez = BFS z vykopané buňky přes vzduch jeskyní a prohlubní (jáma: pod povrchem sousedního sloupce) a buňky s pohyblivou vodou, nejvýš ±7 sloupců a ±16 vrstev, + okraj 2, nahoru po nejvyšší povrch + 1. V něm běží `voda_sim.gd` beze změny (kopie z lozika-studie, parametry ze sdílené tabulky, výchozí rychlosti voda-studie, bez odparu, strany zavřené), nepropustné buňky mají kapacitu 0 jako v gen-v3. Ustálení: největší změna buňky < 5·10⁻⁵ za tik 5 tiků po sobě (strop 1 500). Zápis zpět do `Block.water` v celých jednotkách 1/4096 se zachováním součtu (zbytky podle desetinné části, při shodě nižší index). Ve hře se tok krokuje v `_process` po 6 ms na snímek a překresluje se jen voda; další kopnutí rozběhnutý tok nejdřív dopočítá, takže výsledek nezávisí na snímcích. Delta kopání nese `flow` (výřez, tiky, přesunuté jednotky, seznam změn vody `[buňka, staré, nové]`). Kontrola jako delta: součet vody bloku po toku = před tokem (vykopaná voda zvlášť v `water_old`), mimo výřez beze změny, voda jen ve vzduchu a propustných buňkách do kapacity, a dalších 30 tiků z výsledku pohne buňkou nejvýš o 0,015 (půl filmu).
- **Zlepšení:** časová řada `42_tok_{0_jama_pred,1_otevreno,2_tik06,3_tik20,4_ustaleno}{,_rez}.png`: jáma 3 × 3 vedle jeskyně s 4,05 buňky vody (kopec 404), stěna prokopaná shora až po hladinu, voda přeteče do jámy (3,87 buňky, ustáleno po 460 tikách). Výřez 9 × 10 × 18 = 1 620 buněk, simulace 278 ms (0,60 ms/tik), kopnutí + tok + kontrola 832 ms synchronně; ve hře 39 snímků (≈ 0,7 s). Kontrola delty OK 25/25 toků na 15 místech (4 recepty × 6 seedů) + 4/4 v písčině, determinismus 15/15 a stejný hash synchronně 2× i po 1, 3 a 7 tikách na snímek. Kopání v suchu (spouštěč nic nenajde) stojí jako dřív (136 ms).
- **Komplikace:** tok mezi bloky zatím ne (výřez končí na hraně bloku, strany zavřené). Výřez s nasyceným pískem je velký (medián 3 120, max 5 040 buněk, tok 136–349 ms, písčina 8 kopnutí dolů 2,4 s synchronně); poslední snímek toku ve hře trvá ~85 ms (konečný zápis, kontrola 30 tiků a překreslení kostek). Voda tenčí než film 0,03 zůstane ležet jako kaluž (vlastnost simulace). Položení bloku do vody vodu v buňce smaže (zapsáno v `water_old`), nevytlačí ji. Simulace je float32 v GDScriptu – backend by musel buď přijmout seznam změn z delty, nebo mít bit po bitu stejnou simulaci.
- **Další krok:** Jan posoudí 42_*; rozhodnout tok přes hranu bloku, vytlačení vody položeným blokem a zda backend tok počítá sám, nebo přebírá změny z delty.

### ✅ Validátor gen-v3 při každém vložení bloku (2026-11-17 20:39 rozhodnutí Jana)
- **Směr:** Jan 20:39: „vždy, 4,5 ms není mnoho“. Přepínač `gen3_proto.validate_on_build` zrušen, validátor běží po každém vygenerování / vložení a výsledek je v `b.gen3.valid`.
- **Zlepšení:** 8/8 bloků ostrova a 40/40 samostatných bloků OK; vektory 7/7 (s `SOIL_COLS` i bez).
- **Komplikace:** 4,1–6,0 ms navíc na vložení (z 400–600 ms).

### 🧪 Prahy rarity-v2 pro gen-v3 (2026-11-17 20:39 · `tools/rarity_calib_v3.gd`)
- **Směr:** Jan 20:39 „můžeš“. Stejný vzorek jako původní kalibrace (4 recepty × bonus {0; 0,12} × 30 seedů = 240 bloků), prahy pro gen-v3 tak, aby podíl tříd odpovídal gen proto s dosavadními prahy rarity-v2 (práh v polovině mezi sousedními skóre, na 0,1). Prahy jdou s generátorem (`Mat.thresholds()`, `--gen=proto` dál používá staré).
- **Zlepšení:** nové prahy `[0; 16,9; 18,7; 19,0; 22,7]` (dosud `[0; 15,9; 19,4; 26,1; 29,9]`), třídy 55/55/11/88/31 proti 54/58/9/88/31 u proto. Se starými prahy by gen-v3 neměl žádný epický ani legendární blok (37/93/110/0/0) – skóre gen-v3 je jen 13,0–25,7 (proto až přes 30). `vectors.json` beze změny, `gen_v3_vectors.json` má nově `material_rarity` a `rarityThresholdsV3`.
- **Komplikace:** pásmo „vzácná“ je úzké (18,7–19,0). Bonus 50 % u gen-v3 třídy nerozděluje tolik jako u proto: proto dává bonusovým blokům epickou nebo legendární v 119/120, gen-v3 jen v 72 % (86/120) a 28 % bloků bez bonusu (33/120) vyjde epických.
- **Další krok:** rozhodnout, jestli má raritu dál určovat podíl tříd, nebo spíš bonus (pak větší bonus rud v zásobníku, nebo raritu počítat ze souhrnu zásobníku na serveru).

### 🧪 Blueprint: tvar povrchu + seed + minerály, vrstvy jako pokračování sousedů (2026-11-18 16:11 · `blueprint-studie/`, shots `45_blueprint_*`)
- **Směr:** Jan 2026-11-18: divák vloží blueprint (louka, kopec, svah, prohlubeň + seed + počty minerálů a kovů, rarita jen z nich). V náhledu se okraje povrchu dorovnají v pásu 4 buněk (harmonická korekce [1][2]). Při potvrzení se hranice vrstev čediče, žuly, vápence, jílu a písku protáhnou ze sousedů (Laplace, Dirichlet ze sousedů, Neumann na volných stranách [3][7]) nad regionální deskou ve světových souřadnicích (fBm s domain warpem [4]). Minerály se vtisknou přesně a jen do povolených hostitelů (`data/mineraly_hostitele.json`, Jan 16:02 [8][9]). Vodu dopočítá vsakování gen-v3. Volitelně eroze kapkami [5].
- **Zlepšení:** skok vrstev na švu 0,07 buňky (nezávislé gen-v3 2,65, uvnitř bloku 0,26). U mezery mezi starými bloky gen-v3 klesne z 1,74 na 0,47. Povrch na švu z 3,86 na 0. Minerály 12/12 přesně, validátor OK. Při nedostatku hostitele se schodek nahlásí. Hash je 2× stejný a po snímcích stejný jako naráz. Vložení trvá 21–95 ms, s erozí +43–103 ms. Scéna je z uzlů s ukazatelem průběhu.
- **Komplikace:** se společnou regionální deskou navazují švy skoro samy (bez Laplace 0,17), takže Laplace je hlavně pro bloky mimo desku. Písek z gen-v3 sousedů nenavazuje (1,53), protože je to vrstva u povrchu. Okraj povrchu je přesně ve výšce souseda, takže šev může působit „vyrovnaně“. Výpočet v float64 zatím není ověřený v C#.
- **Další krok:** Jan rozhodne o otevřených otázkách v `blueprint-studie/PROP.md` (nedostatek hostitele, šev povrchu, volné strany, seed desky, odebrání bloku, aritmetika na serveru).

### 🧪 Blueprint v2: tabulka pořadí 64 hornin a vrstvy podle terénu (hora, kopec, prohlubeň, sopka) (2026-11-18 16:45 · `blueprint-studie/`, shots `46_horniny_*`)
- **Směr:** Jan 16:26–16:38: horniny podle pořadí kůry od Gemini [10] (`data/poradi_hornin.json`, 65 hornin, aktivní podmnožina 17), minerály jen v hostitelích (diamanty v kimberlitu, drahokamy v pegmatitu, Fe-Ti v gabru, uhlí v sedimentech). Vrstvy se ohýbají podle skici [11] a představy řezu [12]: hora je antiklinála s jádrem z krystalinika a sněhem, kopec vrstvy ohne, prohlubeň je prohne, sopka (nový typ) má vrstvy sbíhavé ke kráteru a sopouch. Tělesa: kimberlitový komín, solný dóm, pegmatit, skarn.
- **Zlepšení:** jádro hory je 40 % krystalinikum a jen 6 % sedimenty (bez deformace 85 % horské kůže). Šev vrstev C 0,38 (A 1,91, B 1,18), povrch 0. Minerály 22/24 přesně, 2 schodky (pegmatit v hoře chybí), validátor OK. Hash 2× stejný. 7 bloků 1,6 s, nejpomalejší blok 386 ms.
- **Komplikace:** tenké vrstvy (1–3 buňky) zhoršují šev oproti v1 (0,08). Horská kůže je pořád 39 % hory. Skarn nepřechází přes šev. Nová id jsou v novém `sdilene/horniny_voda.json`, hlavní tabulka zůstala beze změny.
- **Další krok:** Jan rozhodne o otázkách v2 v `blueprint-studie/PROP.md` (podmnožina pro region nebo blok, vynucení pegmatitu, kůže hory, četnost těles, sloučení tabulek).

### 🧪 Blueprint v2.1: vrstvy jako funkce nezávislé na rozlišení, sousedé jako výchozí bod, klíny, dutiny (2026-11-18 17:20 · `blueprint-studie/scripts/bp/geo_fn.gd`, shots `46_horniny_klin`, `_rozliseni`, `_rezervoar_jeskyne`, `_rez_hora_*`)
- **Směr:** Jan 16:40–17:01: buňky jsou jen vzorky funkcí v metrech [18]. Hranice začínají u sousedů (Dirichlet, jinak regionální základ) a do 3 m přejdou v tvar blueprintu. Navazuje se v mocnostech, takže vrstva, kterou blok nemá, vnikne klínem nebo se vyklíní [16][17]. Dva typy hor (vyzdvižená, zvrásněná). VODA a VZDUCH v seznamu materiálů = rezervoár v nepropustné hornině a jeskyně pod nosným stropem [19]. Pevnost load/cantilever jen jako data v tabulkách.
- **Zlepšení:** 16 vs. 32 shoda 94,9 % (pevné/vzduch 99,7 %), počty přesně × 8. Šev vrstev 0,08, skok mocnosti na švu 0, náhlé objevení vrstvy na švu 0 (bez navázání 12, u klínu 40). Klín ze skici sedí. Jeskyně 90/90, rezervoár 60/60, validátor OK.
- **Komplikace:** uvnitř bloků jsou strmé přechody přítomnosti vrstev, skarn je jen svislý, voda se vzorkuje jen při 16. `sdilene/materialy_voda.json` má nová pole `load`/`cantilever`, takže kopie v `godot-prototyp/data` není shodná (obnoví `tools/sync_shared_table.sh`).
- **Další krok:** Jan rozhodne o otázkách v2.1 v `blueprint-studie/PROP.md` (délka klínu, regionální základ, pevnost, tvary dutin).

### 🧪 Blueprint v2.2: volná strana podle blueprintu, nejvýš jedna dutina na blok (2026-11-18 18:15 · `blueprint-studie/`, shot `46_horniny_rezervoar_jeskyne`)
- **Směr:** Jan 17:38: strana bez souseda má vrstvy z blueprintu (tak jak je to teď). V bloku je buď nic, nebo jeden rezervoár, nebo jedna jeskyně, tvar je jedno. Délku klínu necháváme.
- **Zlepšení:** `BP.validate` odmítne VODU + VZDUCH (`blueprint.cavity_conflict`) a generátor pak dutinu nevytvoří. Dutina roste jako jedna souvislá komponenta (předtím jeskyně měla 2 kusy). Test pravidla OK, jeskyně 90/90 ve svahu (1,1), rezervoár 60/60 v kopci (2,2). Determinismus, po snímcích = naráz i v1 test OK.
- **Komplikace:** žádná nová. Kopie sdílené tabulky v `godot-prototyp/data` je pořád neshodná (pole pevnosti), prototyp jsem neměnil.
- **Další krok:** Jan rozhodne, jestli obnovit kopii tabulky v prototypu (`tools/sync_shared_table.sh`) a jestli doladit délku klínu.

### 🧪 Blueprint v3 / E47: eroze po vrstvách a tok vody na blocích v2 (2026-11-18 18:40 · `blueprint-studie/scripts/voda/`, shots `47_voda_eroze_*`)
- **Směr:** Jan 17:47–18:05: pustit vodu a erozi na nové bloky v2 a ukázat, co eroze udělá s vrstvami a se švy.
- **Zlepšení:** eroze mění jen funkci povrchu, hranice vrstev zůstávají. Koryta prořízly půdu a horniny na svazích hor a sopky, nános štěrku a písku je v prohlubni. Režim s připnutým okrajem má šev povrchu 0,00 a šev vrstev 0,09 jako před erozí. Voda (voda_sim přes celý svět): jezírko v prohlubni a stružky na svazích. Bilance vody sedí na 1e-5, eroze je deterministická.
- **Komplikace:** původní konstanty eroze jsou na v2 moc silné (vrchol hory −8,6 m), proto slabší výchozí. Eroze tok vody nesoustředila do koryt (nejsilnějších 5 % sloupců nese 42 → 37 % toku). Blok erodovaný sám rozbije šev jen při silné erozi.
- **Další krok:** Jan rozhodne, jestli erozi dělat po blocích s připnutým okrajem, nebo jen na hrubém světě (E49).

### 🧪 Blueprint v3 / E48: 3D grafy funkcí vrstev jako GIF (2026-11-18 18:45 · `blueprint-studie/tools/gif_funkce.py`, shots `48_funkce_*.gif`)
- **Směr:** Jan: hranice vrstev a povrch jako spojité funkce v krychli bloku, bez textu, vrstvy přibývají zdola nahoru, pomalá rotace.
- **Zlepšení:** 6 GIFů (nížina, hora vyzdvižená, hora zvrásněná, sopka, jezero, klín) po 88 snímcích, 1,9–2,7 MB. Vzorkování 25 × 25 na blok, hustší než řídicí mřížka. Vyklíněné vrstvy jsou vidět jako díry v ploše.
- **Komplikace:** jádro hory, sopouch a tělesa nejsou hranice vrstev, takže v grafech chybí. matplotlib občas prostrčí kus nižší plochy.
- **Další krok:** případně přidat jádro a sopouch jako vlastní plochy.

### 🧪 Blueprint v3 / E49: malý svět 8 × 8 – hrubě celý svět, dlaždice, detail od první (2026-11-18 18:55 · `blueprint-studie/scripts/svet8/`, shots `49_svet_8x8_faze.gif`, `49_svet_8x8_*.png`)
- **Směr:** Janův spojený nápad: hrubý svět naráz (terén, déšť, eroze a řeky, biomy) → řez na dlaždice s typem a podmnožinou hornin → detail dlaždic od první s navázáním na sousedy.
- **Zlepšení:** celý svět 8 × 8 za 15–17 s (hrubá fáze 0,6 s, 64 dlaždic po 0,25 s). Švy povrchu 0,00, skok mocnosti na švu 0, validátor 64/64, deterministické. Volná strana povrchu bere hrubý svět. V rohu má skutečný soused přednost (sled 46 i v1 beze změny hashe).
- **Komplikace:** švy vrstev 0,48 s typem hory po dlaždicích. Příčina je pravidlo jádra vyzdvižené hory, které přes šev nenavazuje. Typ hory po masivech to snížil na 0,16 (všechny hory zvrásněné 0,03).
- **Další krok:** Jan rozhodne, jestli jádro vyzdvižené hory udělat jako navazovanou funkci, nebo typ hory určovat jen pro celý masiv.

### 🧪 Blueprint v3 / E47b+c: strže ~2 m, ponory, vodopády; voda jen z pramenů, okraj ostrova, lokální přepočet, plnění tůní (2026-11-18 19:51 · `blueprint-studie/scripts/voda/strze.gd`, `prameny.gd`, `tok.gd`, shots `47b_*`)
- **Směr:** Jan (19:14–19:48): strže ~2 m s proměnnou hloubkou, ponory, vodopády. Déšť jen vizuální, voda jen z pramenů. Nic se nemění → nic se nepočítá. Tůně se plní předpočítanými událostmi a mají odtok do podzemí. Okraj mapy = okraj plovoucího ostrova.
- **Zlepšení:** strže medián 2,00 m (p90 3,8 m), 7 vodopádů ve strži (max 4,1 m) s tůní. Soustředění toku opraveno (42 % → 57 % toku v 5 % sloupců, varianta z plochy). Prameny: 7 (18 l/s). Okraj: 85 % vody přepadá po povrchu, 2,5 l/s vyvěračkami ve stěně.
- **Zlepšení:** jezero 162 m³ je plné za 28,5 h (10 událostí). Lokální přepočet: změna u sucha 0 sloupců a 0,2 ms, hráz 585 sloupců a 20 ms, vždy shodné s plným přepočtem. Test Janova příkladu 1/t, 8, 0,5 → 16 t OK.
- **Komplikace:** koryta jsou krátké úseky (malý svět, malá povodí). Krasová vyvěračka 0. Hráz na svahu tůň nevytvořila (potok ji obtekl). Podzemní tok vede zatím zjednodušeně k nejbližšímu okraji.
- **Další krok:** Jan rozhodne, jak daleko vést podzemní tok (sledovat propustnou vrstvu?) a jestli má mít krasová vyvěračka vlastní pravidlo. Starší otevřené otázky (eroze po blocích vs hrubý svět, jádro hory přes šev, minerály z hrubého světa) zůstávají.

### 📏 E96: ostrov = jeden blok 128 m z funkce světa, rozhodnutí Jana 2026-11-20 11:48 (2026-11-20 13:01 · `godot-prototyp/scripts/teren/blok96.gd`, `scripts/island.gd`, `scripts/demo/blok128_demo.gd`, `tools/blok128_e96.gd`, příznaky `p96_blok128` (vyp), `p96_lod_zaber`, větev a tag `e96-blok128`, data `blueprint-studie/shots/e96/`, snímky `willage-ideas/shots-e96/`)
- **Směr:** 16 × 16 herních bloků po 8 m z `lod90.h_m` (E90) přes cestu `base_hm` (E49) → geologie, voda E68, kopání, vegetace a kamera beze změny modulů. LOD přehledu sloupce 1 m z E90 nad záběrem 64 m.
- **Zlepšení:** celý blok 128 m hratelný, voda povrch + podzemí na celém bloku, start na rovném místě, rostliny ne v tůních. Přehled s LOD 139 k trojúhelníků a 35 draw calls místo 9,8 M a 7 721.
- **Komplikace:** načtení 140 s (bloky 60 s, voda 50 s), výkop 27–41 s (podzemí 22–27 s), RSS 2,5 GB, herní kamera 5,2 M trojúhelníků a 3 556 draw calls. Tůně 22 % plochy. Výška jen 16–30 m (sloupec 32 m). Na telefonu dnes nehratelné.
- **Další krok (Jan):** viz TODO „Rozhodnutí Jana“ E96.

### 📏 Blok 4 / E94: scéna v metrech a převod na jednotky.gd, rozhodnutí Jana 2026-11-20 11:04 (2026-11-20 11:35 · `godot-prototyp/scripts/jednotky.gd`, `blueprint-studie/scripts/voda/litry.gd`, `tools/meritko_e94.gd`, `tools/litry_e94.gd`, příznaky `p89_meritko` (na větvi zap), `p94_hora_k`, větev a tag `e94-metry`, data `blueprint-studie/shots/e94/`)
- **Směr:** E89 otázky 1–4 = ano. Ve scéně platí 1 jednotka = 1 m. Konstanty se převedly na modul soubor po souboru a l → m³ má jeden tvar. Stromy, stavby, kamera a mlha jsou v metrech a ve smyčkách jsou jen konstanty modulu.
- **Zlepšení:** 30 vlastních skriptů bere `BS`/`BH`/`CELL_H` z `jednotky.gd`. Otisky buněk, sítí, odkrytí a vegetace jsou stejné ve všech 40 commitech, `voda_e66` d7aedf3a6d9d10e8 → 63d7b89a91385a79 s 0 neshodami a `port_studie` má 0 změn. l → m³ jde jen dělením (`voda/litry.gd`). Ve scéně v metrech už stromy a domky nejsou zúžené a kamera, zoom, mlha a body trasy počítají v metrech. Rychlost je stejná (síť 187 → 185 ms), konstanta modulu stojí ve smyčce stejně jako literál, volání funkce 4,5× víc.
- **Komplikace:** otisky vody se sjednocením nezměnily, protože na ostrově START je 0 rozdílných bitů v 79 495 hodnotách. Stromy 3,5–4 m při hustotě po buňkách zakryjí louku. Hora se v bloku 8 m nedá zvednout nad 30,5 m (`p94_hora_k` 1,5: vrchol 10,5 m nad loukou). S vyšší horou má lokální přepočet vody 162 neshod (výkopy 4–5), stejně i na main, takže je to stará chyba vody.
- **Rozhodnutí Jana 11:39 (E94b):** velikost vegetace 0,5 (`p94_meritko_veg`): listnáč 1,75 m, jehličnan 2 m, hustota zatím beze změny, otisky výchozí hry stejné (snímky `94_vegm05_*`).
- **Další krok (Jan):** sloučit? hustota stromů na m² (později)? půdorysy staveb? cesty 1 m? hora `p94_hora_k` nebo E87/E92? opravit neshody lokálního přepočtu?

### 📏 Blok 4 / E89: oddělené typy jednotek (2026-11-20 07:19 · `godot-prototyp/scripts/jednotky.gd`, `tools/jednotky_e89.py` + `.gd`, příznak `p89_meritko`, větev `e89-jednotky`, data `blueprint-studie/shots/e89/`)
- **Směr:** TODO Blok 4, první bod: metry pro fyziku a vodu, herní jednotky 0,25 m, hustota vzorkování a celočíselná mřížka na jednom místě. Hydraulika zůstává v m, s, l/s.
- **Zjištění:** konstanty bloku rozepsané (BS 33×, BH 18×, CELL_H 9×), dvě konvence os indexu (stejná čísla), l → m³ dvakrát jinak (13 % průtoků jiný poslední bit), `ug_cell_m3` s výchozí 0,125 i 1,0. Scéna kreslí buňku 1 × 1 × 0,5 → vodorovně natažená 2×.
- **Výsledek:** modul bez chyb (tam a zpět, vnoření, index pro 16–128), volání 3–4× dražší než výraz. `p89_meritko` ukáže scénu v metrech, výchozí hra beze změny.
- **Další krok (Jan):** scéna v metrech? postupný převod konstant? jeden tvar l → m³? vegetace a stavby v metrech?
### 🧪 Blueprint v3 / E87: jádro vyzdvižené hory přes více bloků (2026-11-20 06:52 · `blueprint-studie/scripts/bp/geo2.gd` (`massif87`), `pipeline.gd`, `geo_fn.gd` + kopie v prototypu, příznak `p87_jadro_hory`, nástroj `tools/jadro_e87.gd`, větev `e87-jadro-hory`, data `blueprint-studie/shots/e87/`)
- **Směr:** TODO Blok 3: masiv hory jako funkce ve světových metrech; volná strana bloku = masiv, soused masivu předá jen odchylku od funkce, při 0,25 m virtuální soused z funkce.
- **Zlepšení:** dnes každý šev mezi horami spadne na 20 m (sedlo 1,7–4 m pod průměrem) a jádro se u okraje utne (3–3,6 m v jednom sloupci). S p87 šev leží ve výšce masivu a skoky na švu jsou stejné jako uvnitř bloku; masiv nezávisí na pořadí (0 neshod), 0,25 m se po přidání sousedů nemění, bilance vody 0, dva běhy stejné. Výchozí hra beze změny.
- **Komplikace:** masiv vedle kopce nebo louky dá stěnu 5–6 m v pásu 2 m; virtuální soused u nížiny nesedí (78–84 buněk 0,25 m); masiv je hladší bez teras; vzorek 0,25 m ~2× pomalejší; jiná voda (2 × 2: 9 → 3 prameny).
- **Další krok (Jan):** zapnout p87; přechod masiv → nížina (podhůří ve funkci, nebo širší pás); vrátit terasy; jak velký má masiv být.

### 🔄 Voda E74–E77 sloučena, přepínače podle Jana (2026-11-20 04:08 · větev `voda-e74-e77-slouceni`, tag `voda-e74-e77-ready`, `tok.solve74`, `ug67._merge_outs72d`, `ostrov_voda.place76`, data `blueprint-studie/shots/voda_e74_e77/`)
- **Směr:** Jan 2026-11-20 01:49 a 03:26: sloučit E74–E77, zapnout obsazování pramenů s hladinou, uložené prameny, slučování do 8 m; E75 a těžba na `cas_hry.gd`.
- **Zlepšení:** výchozí ostrov beze změny otisku (63d7b89a91385a79), 0 neshod, chyba 0 ve všech testech, druhý běh bitově stejný; neobsazený pramen už vodu ze světa nepouští; nové postavení a načtení ostrova = lokální stav; slučování nejdál 8 m.
- **Komplikace:** plný výpočet +0,6 s; první verze hladiny 25,7 s (zamítnuta); 12 drobných výstupů na okraji E67 zůstává; testy bez hráče (smyčka E68, kras E75) mají těleso plné.
- **Další krok (Jan):** fast-forward `main`; rozhodnout slučování drobných výstupů mezi sebou a vykreslení neobsazeného pramene.

### 🔄 Blueprint v3 / E77: čas hry 1 herní den = 1 hodina (2026-11-20 00:57 · `blueprint-studie/scripts/voda/cas_hry.gd`, `p71_cas` 24, `sdilene/*_voda.json`, větev `e77-cas-hodina`)
- **Směr:** rozhodnutí Jana 2026-11-19 22:19 po testech vody: faktor času 144 → 24, jedno místo pro převody.
- **Zlepšení:** výchozí hra beze změny (stejný otisk, 0 neshod). E67 jen jiný objem v pasti a otisk. Události reálně 6× delší (eroze E51 23 → 139 min).
- **Komplikace:** v E69 voda u E67 vyteče o vrstvu výš (kapacita dolů 6× menší). E75, E76 a studie těžby mají vlastní převod, upraví se při sloučení.
- **Další krok:** sloučení; pak převést E75 a těžbu na `cas_hry.gd`.
### 🔄 Blueprint v3 / E76: voda po přenosu výřezu, uložené prameny (2026-11-20 00:49 · prototyp `scripts/voda/prenos76.gd`, `ostrov_voda.gd`, `ug_funkce.gd` (`bands76`), příznak `p76_prameny`, větev `e76-voda-po-prenosu`)
- **Směr:** TODO Přenos terénu „Voda se nepřenáší hotová“ a nález E74: výřez nese zdroje, materiály a geometrii, voda se po vložení počítá znovu a události se plánují z ustáleného stavu.
- **Zlepšení:** nové postavení i načtení po výkopech = lokální stav (0 neshod, uloženo 524 B). Výřez vložený vedle bloků i o ±4 buňky: lokální = plný, bilance 0, horniny 100 % jako v původu. Přeplánování 61–104 ms, jen ~380 z 1280 sloupců, stejný plán jako úplné.
- **Komplikace:** bez uložených pramenů se prameny přesunou i jinde a lokální vložení chybí 1,5–3 l/s. Lokální vložení je jen o 10–40 % rychlejší (podzemí znovu celé). Otočení, kras E75 a obsazení E74 chybí.
- **Další krok:** Jan rozhodne o zapnutí `p76_prameny`; podzemí po vložení stavět jen pro nový blok; datová smlouva výřezu s backendem.
### 🔄 Blueprint v3 / E75: kras – rozpouštění v podzemí po tělesech (2026-11-20 00:40 · `blueprint-studie/scripts/kras75/kras75.gd`, prototyp `scripts/voda/podzemi/kras75.gd`, `ostrov_voda.gd`, `sdilene/materialy_voda.json`, příznak `p75_kras`, větev `e75-kras`)
- **Směr:** TODO Model světa (Jan 2026-11-19 20:53): rozpouštění z průtoku tělesem jako hodnota u tělesa, dutina po prahu, buňky až při prokopání. Rozpustnost ve sdílené tabulce (vápenec 0,2 kg/m³, dolomit 0,15, sádrovec 2,5, sůl 360).
- **Zlepšení:** události jako E51 (odpočet do prahu jedné buňky), dutina u hladiny, zpětná vazba do vody (pórovitost, propustnost) s lokálním přepočtem E68. Test: vápenec první buňka za 331 herních dní (55 h hraní), sádrovec 22 dní (3,8 h), sůl 0,15 dne (1,5 min); 0 neshod, stejný otisk v obou pořadích výkopů. Výchozí hra beze změny.
- **Komplikace:** na ostrově voda k rozpustné hornině nedojde (hladina v půdě a písku) → 0 rozpouštění. S krycí vrstvou v tělese dá lokální přepočet jiné bity (≤ 9e-17). Propojení těles dutinou chybí.
- **Další krok:** Jan rozhodne o zrychlení (`p75_zrychleni`) a jestli má ostrov mít vápenec u hladiny (kras ve generátoru).
### 🧪 Blueprint v3 / E74: hladina podzemní vody jako plocha gw(x, y) (2026-11-20 00:20 · `blueprint-studie/scripts/gw74/gw74.gd`, prototyp `scripts/voda/podzemi/gw74.gd`, příznaky `p74_gw`, `p74_vyzvednout`, větev `e74-gw-plocha`)
- **Směr:** Jan 20:47 / 20:49: řešiče dávají jen hrubý stav po tělesech, voda v podzemí se drží jako plocha (jako `bs[k]`), buňky se vzorkují až při kontaktu, výtok se jen vykreslí, dokud se pramen neobsadí.
- **Zlepšení:** kompaktní plocha 9,4 kB proti 1,6 MB pásem a 108 kB výsledků těles. Objem sedí s E52 / E58 / E67 (float32). Vzorkování výkopu ~50 µs. Po výkopech 0 neshod a stejný otisk v obou pořadích. Výchozí hra beze změny.
- **Komplikace:** jedna výška nestačí (těleso přes víc vrstev → 2–3 intervaly ve sloupci; řešeno pravidlem z geologie + výjimkami). E67 vodu skoro neukládá, jeho výtoky musí dál dávat řešič. Neobsazený výtok zatím voda opouští svět.
- **Další krok:** Jan rozhodne, jestli neobsazený výtok má zvedat hladinu tělesa, a jestli zapnout obsazování pramenů ve hře. Plochu stavět jen pro dotčené těleso.

### 🔄 Blueprint v3 / E73: opravy nálezů E68 (2026-11-19 23:45 · `blueprint-studie/scripts/voda/tok.gd`, `alg60/tok60.gd`, `hydro68/hydro68.gd`, `podzemi52/ug67.gd`, příznaky `p73_vyver`, `p73_pritok`, `p73_zrychleni`, `p73_prusak_tok`, větev `e73-nalezy-e68`)
- **Směr:** TODO Voda: pramen ve vlastní tůni, přítok tůně jako součet, zrychlení pomalé smyčky, E67 „vše prosákne“ ≠ uzavřené.
- **Zlepšení:** ostrov bez cyklu, bilance přesně 0 (dřív −0,02 l/s), 3 kola místo 4, výkop ⌀ 1,1 → 0,76 s, 0 neshod, stejný otisk v obou pořadích. Test smyčky 68 → 17 kol, pretok = auto. Opravena chyba plného výpočtu (chyběly prameny E67). Výchozí zapnuto.
- **Komplikace:** první pravidlo pro vývěrovou tůň kmitalo (zamítnuto). Pramen ve vlastní tůni potřebuje i přítok jako součet. Zrychlení na ostrově nic nezrychlí (smyčky jsou krátké).
- **Další krok:** Jan schválí výchozí hodnoty a sloučení; dál `p72_prusak` a limit vzdálenosti slučování.

### 🔄 Blueprint v3 / E68: jednotný krok hydrologie povrch + podzemí (2026-11-19 23:10 · `blueprint-studie/scripts/hydro68/hydro68.gd`, prototyp `scripts/voda/hydro68.gd`, příznak `p68_hydro`, větev `e68-orchestrator`)
- **Směr:** TODO Voda E68: jedno místo pro smyčku povrch ↔ podzemí, společná bilance, otisk, kola do ustálení.
- **Zlepšení:** smyčka tůň → průsak → pramen → tůň se dopočítá do ustálení (test: chyba bilance 61 % → 0, 13 kol). Opakující se stav se pozná (cyklus). Na ostrově stejný výsledek i čas, 0 neshod, stejný otisk v obou pořadích výkopů. Výchozí zapnuto.
- **Komplikace:** na ostrově pramen přeskakuje mezi dvěma prohlubněmi (cyklus perioda 2, bilance −0,02 l/s) – nevyřešeno, jen nahlášeno. Pomalé smyčky potřebují desítky kol.
- **Další krok:** pravidlo pro pramen v prohlubni, kterou sám zavodní; přítok tůně jako součet přítoků.

### 🔗 Blueprint v3 / E72: slučování drobných výstupů a průsaků podzemí pod prahem (2026-11-19 22:35 · `blueprint-studie/scripts/podzemi52/ug67.gd` příznaky `p72_slucovat`, `p72_prusak`, větev `e68-orchestrator`)
- **Směr:** Jan 22:24: drobné průsaky a přelivy pod prahem slučovat (stávající `p67_prune_min` 0,1 l/s), nejen skrýt při kreslení.
- **Zlepšení:** ostrov 150 → 6 výstupů (119 drobných → 0), Σ 4,10 l/s, bilance a symetrie přesné, výkopy 0 neshod, o 10–20 % rychlejší. Nalezena a opravena chyba E71: past znovu dělila už odeslaný průsak (+0,317 l/s navíc ve variantě bez okraje).
- **Komplikace:** průsak protékané vody (E71 P) je na pásmo vždy pod prahem, takže se slučováním zmizí (kupole 0,045 → 0). Výstupy se slučují až přes 19 sloupců.
- **Další krok:** Jan rozhodne o `p72_prusak` a o omezení vzdálenosti slučování.

### 🪨 Blueprint v3 / E71: kapacita průtoku dolů podle vrstvy a průsak protékané vody (2026-11-19 22:40 · `blueprint-studie/scripts/podzemi52/ug67.gd` příznaky `p71_kapacita`, `p71_prusak`, větev `e71-kapacita-dolu`)
- **Směr:** negativa E69: vrstvy propouštěly dolů vše, protékaná voda neprosakovala.
- **Zlepšení:** referenční sloupec 1 l/s s vrstvami 1,0 … 0,2 l/s dá přesně 0,2 l/s z každé vrstvy. Symetrie a bilance přesné, výkopy 0 neshod. Průsak protékané vody v kupoli 0 → 0,045–0,163 l/s (E58 0,176). Výchozí zapnuto (jen E67 pretok).
- **Komplikace:** voda na ostrově vytéká v průměru níž (18,34 → 17,74 m), výstupů 86 → 150 (119 drobných pod 0,02 l/s). Podzemí +20–40 % času (< 0,1 s). Dvě chyby nalezené testem opraveny (pojistka kroků, plochá vrstva podle id).
- **Další krok:** slučovat i drobné průsaky pastí; Jan rozhodne o jednotkách času (p71_cas).

### 🧮 Blueprint v3 / E70: harmonický průměr propustností pro dělení do stran, jen přepínač (2026-11-19 22:10 · `blueprint-studie/tools/e70.gd`, `scripts/podzemi52/ug67.gd` příznak `p70_prumer`, větev `e70-harmonicky-prumer`)
- **Směr:** úkol z TODO (Voda): aby jíl brzdil i sousední písek.
- **Zlepšení:** přepínač `pomer | harmonicky`, symetrie a bilance beze změny, čas beze změny. Voda v jílu už není tolik vysávaná pískem (94 → 65 %).
- **Komplikace:** opačným směrem (z písku) jde do jílu víc (5,7 → 10,2 %); normované dělení neumí skutečné brzdění. Startovní ostrov bitově beze změny (zdroje pod prahem slučování), bez slučování přesun 0,2 % vody.
- **Další krok:** výchozí zůstává `pomer`; zapnout spolu se svislou kapacitou vrstev / Darcy, až bude.

### ⚖️ Blueprint v3 / E69: test symetrie a bilance podzemí, oprava remíz (2026-11-19 21:50 · `blueprint-studie/tools/e69.gd`, `scripts/podzemi52/ug67.gd` příznak `p69_remizy`, větev `e69-symetrie-test`)
- **Směr:** úkol z TODO (Voda): zdroj 1 l/s, vrstvy 1,0 / 0,8 / 0,6 / 0,4 / 0,2, nepropustné podloží, symetrický terén → symetrický výsledek, voda se neztratí.
- **Zlepšení:** bilance přesná všude (chyba ≤ 1e-12 l/s). Nesymetrie E67 z remíz podle id (slučování větví: kupole 0,5 l/s jedním směrem; past s výstupy ve stejné výšce: vše v jednom bodě) opravena dělením rovným dílem → symetrie 0 ve všech tvarech.
- **Komplikace:** propustnosti vrstev se v E67 projeví jen do stran (dolů jde vždy vše), referenční „kapacitní“ profil nesplní. Na ostrově +13 % mokrých pásem (remízy tam nastávají). E58 má z konstrukce jeden výstup.
- **Další krok:** Jan rozhodne o odškrtnutí v TODO a zda chce svislou kapacitu vrstev jako nový úkol.

### 🧱 Blueprint v3 / E64: sestup bez závislosti na pořadí, oprava se zárukou shody, kroky R, P z paměti (2026-11-19 13:50 · `blueprint-studie/scripts/alg64/`, shot `64_podzemi.png`)
- **Směr:** Jan 12:36 „Jon určitě to zkus.“ Vychází z rešerše Gemini. K = halda (hodnota, id), ostrá zlepšení bez ε.
  I = oprava přes všechny hrany do S. R = kroky po počtu operací. M = test více hráčů. V = komprese sloupců.
- **Zlepšení:**
  - Shoda s plným přepočtem je dokázaná (náčrt v PROP E64) a ověřená otisky: 3 × 20 výkopů, 0 neshod.
  - Fuzz pořadí: K má 1 otisk, E63 E 2 různé.
  - Dva až tři hráči v libovolném pořadí, i během kroků R: 20 / 20 kontrol = čerstvý výpočet, na konci stejný otisk.
  - Průměr výkopu 94 / 111 / 90 → 27 / 20 / 38 ms (K+I+P). Výkop z E63 za 461 ms trvá 10 ms.
  - Server jen za podzemí 7,5 % → 3,2 % jádra (50 × 20/min).
  - R s rozpočtem 2k drží nejhorší výkop pod 16 ms na krok (s64, 158 kroků).
- **Komplikace:**
  - Kmenový výkop (S 30–45 tisíc pásem) trvá bez R 0,4–0,6 s, víc než v E63.
  - Stav sestupu má 40 MB místo 16 MB.
  - Okamžitá část R (prameny u výkopu hned) není. Zveřejní se až celý výsledek.
- **Další krok:** vážit operace floodu v rozpočtu R, okamžitá část R, snížit režii kroku 0 (ug58.edit, ~10–25 ms).

### 📦 Těžba a rozklad hornin přesunuty do tezba-studie (2026-11-19 13:55, Jan)
- Jan: těžbu a rozklad hornin dát do samostatné studie.
- Rozhodnutí 13:23 a 13:31, hypotézy 13:27–13:39 a návrh **T01 (dříve E65)** jsou v `tezba-studie/` (README, PROP, DENIK, ZDROJE [1]–[28], tabulka `tezba-studie/data/horniny_tezba_navrh.json`).
- Vodní tabulky ve `sdilene/` a práce v blueprint-studii se tím nemění.

### 🧱 Blueprint v3 / E63: přeliv po výkopu 2,3 s → 0,09 s, lokální oprava sestupu (2026-11-19 09:45 · `blueprint-studie/scripts/alg58/ug58.gd` příznaky E, I, shot `63_podzemi.png`)
- **Směr:** Jan 08:39 „Zkus tu optimalizaci o které jsi psal.“ Nejdřív profil:
  - 98 % času je kapilární sestup od vstupů (~118 000 pásem).
  - Plnění tůně je jen 1,5 %.
  - Plánované pokračování floodu od výkopu proto nemělo smysl a nedělal jsem ho.
- **Zlepšení:** E = stejný sestup bez volání funkcí (3,6×). I = po výkopu se přepočte jen podstrom pásem, která
  hodnotu dostala přes vykopaný sloupec (průměr ~300 pásem). 0 neshod na s16 / s32 / s64.

  | výkop průměr / max ms | s16 | s32 | s64 |
  |---|---|---|---|
  | base | 6191 / 6653 | 6204 / 6738 | 5802 / 6310 |
  | A+B+C | 3503 / 4170 | 3460 / 3764 | 3423 / 3987 |
  | +D | 2541 / 3588 | 2393 / 3480 | 2320 / 3346 |
  | +E | 682 / 947 | 672 / 984 | 649 / 998 |
  | +E+I | 94 / 144 | 111 / 461 | 90 / 164 |

- **Server jen za podzemí:**

  | | +D | +E+I |
  |---|---|---|
  | 50 × 20/min | 193 % | 7,5 % |
  | 50 × 4/min | 39 % | 1,5 % |
  | 10 × 4/min | 7,7 % | 0,3 % |

- **Paměť:** +8,5 MB (2 volání) / +16,3 MB (4 volání) navíc k 15 MB z D.
- **Komplikace:**
  - Shoda I je ověřená testy, ne dokázaná. Sestup s tolerancí ε může záviset na pořadí.
  - Max 461 ms na s32 (jeden výkop s velkým podstromem).
  - Dvě zastavení boxu (249 s / 355 s) jsem přeměřil.
- **Testy:** všechny VŠE OK, hashe E61 beze změny. Výchozí hodnoty beze změny.
- **Další krok:** Jan rozhodne, jestli E+I převzít. Zbytek času tvoří plný flood a průsak (~35 ms na volání).

### 🧱 Blueprint v3 / E62: preliv v grafu těles, přesné, ale pomalé (2026-11-19 05:15 · `blueprint-studie/scripts/alg58/ug58.gd` příznak D, `tools/e62_dno.gd`)
- Výsledek prelivu se po výkopu přepočítá jen tehdy, když se změnila pásma, která četl. Žádné neshody (s16 / s32 /
  s64), ale výkop trvá dál 2,7–3,0 s (A+B+C 3,4 s, base 6,0 s).
- Kope se u vstupů a tam tůň prelivu sahá k povrchu, takže přepočet je opravdu potřeba. Na ms je potřeba lokální
  oprava prelivu, zatím neudělaná.
- Server za podzemí (50 × 20 / min): 224 % jádra.
- **Průsak 0,378 → 0:** prachovec a flyš kolem tělesa mají ve v4 perm 0 (K 1e-9). Dřív měly 0,1 / 0,15 a slabě
  prosakovaly.

### 💧 Blueprint v3 / E61: reálné vodní hodnoty převzaty do sdílených tabulek, na pokyn Jana 04:39 (2026-11-19 04:50 · `sdilene/materialy_voda.json` v4, `horniny_voda.json` v2, `blueprint-studie/tools/materialy61.py`, změny `shots/e61/zmeny_tabulek.md`)
- Převzaté hodnoty E59 pro 66 materiálů:
  - perm = (log10 K + 9) / 6
  - por = n, ret = n − Sy
  - ero_v / sed_v podle Hjulströma
  - pole K_ms, Sy, režim
- Vápenec má perm 0,246. Tráva a hlína ~0,6.
- Zálohy v3 / v1 a staré výsledky testů jsou v `blueprint-studie/shots/e61/`.
- **Testy:** všechny VŠE OK. Hashe se změnily podle očekávání:
  - v1: 45f42cd5 → dda863fe
  - sled46: 00dc4dc6 → d8af7f59
  - svet8: f08f5600 → ec0681cc
  - voda: 36236d38 → a1413675
  - voda_b: 604e5080 → 5ae2b366
  - --b: e89b4b1d → e8cbbc78
- **Co se změnilo:**
  - Déšť: odteklo 683 → 320 buněk, kaluže 9,4 → 2,6 m³, protože víc vsakuje do trávy a hlíny.
  - E51: události 2893 → 893.
  - E54 tůň: 223 → 97 událostí, tůň 114 → 195 sloupců.
  - Průsak podzemí světa: 0,378 → 0 l/s.
- **Test tůně:** předpokládal perm 0,5, teď počítá pit_q z tabulky. Janův příklad (16 t) platí dál.
- **Negativa:**
  - Mění se i prototyp, voda-studie a lozika-studie, protože čtou stejnou tabulku. Jejich kód jsem neměnil ani nespouštěl.
  - Snímky nejsou překreslené.
  - Pole režim kód zatím nečte.
  - Podzemí A+B+C je s v4 pomalé: 3,4 s na výkop místo 1 ms, base 6,0 s. Hlavní těleso je teď v režimu přeliv a graf
    těles B ho neumí, takže přeliv pro B je další úkol.

### ⚡ Blueprint v3 / E60: oprava součtu průsaku, povrch 4× rychleji po výkopu, graf pánví přesný (2026-11-19 04:40 · `blueprint-studie/scripts/alg60/tok60.gd`, `tools/alg60_*.gd`, shot `60_povrch.png`)

- **Σ průsak 0,756 byla chyba měření.**
  - Smyčka povrch ↔ podzemí volá těleso v každém kole a záznam sčítal všechna kola.
  - Po opravě je průsak 0,378 l/s při 16 / 32 / 64, stejný jako svět, 0 neshod.
- **Lokální přepočet povrchu** (bit po bitu stejný jako `tok.update`, 60 výkopů, 0 neshod):

  | mapa | před | po | 50 hráčů × 20 úprav/min |
  |---|---|---|---|
  | 128² | 3,1 ms | 1,1 ms | 5,3 → 2,0 % jádra |
  | 256² | 11,8 ms | 3,4 ms | 19,7 → 5,7 % |
  | 512² | 41,8 ms | 10,2 ms | 69,8 → 17,1 % |

- **Graf pánví B** = priority-flood bez ε přesně, 0 rozdílných buněk. Rozdíl 1818 / 1878 jsou „tůně z ε“ na
  rovinách. B + ε dopočet je bit po bitu stejný jako tok.gd, ale 15× pomalejší.
- **Negativa:**
  - Menší okno je rychlejší, ale chybné (eff až 2,24 l/s), takže zůstává okno 24.
  - Flood okna je dál 62 % času.
  - Rozhraní `touched` vrací méně buněk.
  - `tok.gd` a výchozí hodnoty jsou beze změny.

### 📚 Blueprint v3 / E59: skutečné vodní vlastnosti materiálů a čas průsaku ve hře, jen návrh (2026-11-19 04:05 · `blueprint-studie/tools/materialy59.py`, návrh `sdilene/materialy_voda_navrh.json`, tabulka `blueprint-studie/shots/materialy59.md`)
- 66 materiálů (12 + 54 hornin, bez vzduchu, sněhu a minerálů) je zařazeno do 18 skupin s reálnými hodnotami:
  - K: Freeze & Cherry, Rawls 1982
  - Sy a zadržení: Johnson 1967
  - eroze a usazování: Hjulström
- Průsak 1 m při spádu 1, čas hry × 144:

  | materiál | herní dny | reálně |
  |---|---|---|
  | písek | 0,03 | 18 s |
  | drn | 0,17 | 2 min |
  | hlína | 0,47 | 5 min |
  | vápenec | 7,7 | 77 min |
  | čedič | 231 | 39 h |
  | jíl | 2 300 | 16 dní |
  | žula | 58 000 | 402 dní |

- Návrh je perm = (log10 K + 9) / 6. K tomu tři režimy podle reálného času:
  - okamžitě: ustálený stav
  - událost: halda E51
  - nepropustné
- Sdílené tabulky jsou beze změny. **Jan rozhodne.**
- **Negativa:**
  - Rozsahy K mají 3–6 řádů, Hjulström je odečtený řádově, zařazení hornin do skupin je moje.
  - Návrh je v konfliktu s rozhodnutím „vápenec nepropustný“ (perm by byl 0,25).
  - Ve hře jsem návrh nezkoušel.

### 🧪 Blueprint v3 / E58: varianty A / B / C a kombinace pro podzemí i povrch (2026-11-19 04:00 · `blueprint-studie/scripts/alg58/`, shots `58_podzemi.png`, `58_povrch.png`, `58_server.png`, devlog `devlog/voda-algoritmy.md`)
- **Směr:** Jan 03:30: spustit navržené varianty (A kbelíková fronta, B graf těles, C lokální přepočet s ranným zastavením) a všechny kombinace. Totéž zkusit na povrchu. Stránka do devlogu.
- **Zlepšení:** podzemí A+B+C: výkop **0,9 ms místo 1704 ms** (max 8,8 ms), plné řešení 0,95 s místo 1,65 s, +14 MB. **0 neshod** s plným řešením při 16 / 32 / 64 i na 100 výkopech. Zátěž 50 hráčů × 20 úprav / min při 128²: 146 % → 4,4 % jádra. Povrch: A bit po bitu shodné, flood 1,3–1,4× rychlejší.
- **Komplikace:** A ani C samy nepomáhají, B samo jen 1,7×. Graf pánví na povrchu je 9× rychlejší, ale nepřesný (chybí ε spád). Časy plnění se po deltě dopočítají až při dotazu.
- **Další krok:** Jan rozhodne, jestli A+B+C nahradí přepočet podzemí v `tok.gd` a jestli zapnout A na povrchu (výchozí vypnuto).

### 🧪 Blueprint v3 / E57: odhad zátěže serveru 10–50 hráčů (2026-11-19 03:05 · `blueprint-studie/PROP.md` E57, jen přepočet)
- **Směr:** Jan 02:52 (nepovinné): kolik serveru stojí 10–50 hráčů, z měření E54 / E55.
- **Zlepšení:** povrchová voda stojí 0,2–12,5 % jádra i při 50 hráčích × 20 úprav / min.
- **Komplikace:** přestavba podzemí 1,3 s na úpravu. Při 5 % úprav v podzemí a 50 hráčích × 20 / min je to 108 % jádra. Četnosti jsou můj odhad.
- **Další krok:** Jan rozhodne: lokální přepočet jen dotčeného tělesa podzemí, nebo dávkování úprav.

### 🧪 Blueprint v3 / E56: mírnější výškové přechody (2026-11-19 03:05 · `blueprint-studie/scripts/svah56/`, shots `56_profil.png`, `56_mapa.png`)
- **Směr:** Jan 21:12: parametr největšího sklonu, měkčí reliéf, širší paty hor; před / po s postavou 2 m.
- **Zlepšení:** sklon ≤ 0,6: nad 45° 21 % → 2,4 % buněk, p95 63° → 42°, schod 7 → 3 buňky. Pata hory 12 → 16–17 m. Švy 0,00, validátor 64/64, výchozí hash beze změny.
- **Komplikace:** se sklonem 1,0 zůstává nad 45° 16 %, protože šum jemného povrchu omezovač hrubé mapy obchází. Medián sklonu roste, údolí se zvedla o 1,5–2 m, louky 24 → 8–10 dlaždic. Při 0,6 je vidět mřížka bloků.
- **Další krok:** Jan zvolí strop sklonu a jestli smí měnit typy dlaždic. Pak případně omezit i jemný povrch.

### 🧪 Blueprint v3 / E55: podzemí podle dna tělesa (2026-11-19 03:00 · `blueprint-studie/scripts/podzemi52/ug_funkce.gd`, shot `55_prameny_prusak.png`)
- **Směr:** Jan 02:52: režim pro každé těleso podle materiálu pod ním (nepropustné → preliv, propustné → nadrz, smíšené → poměrem plochy).
- **Zlepšení:** průsak 0,377 l/s, výtok 2,485 l/s místo 2,86 / 0 z E52. Výsledek stejný pro 16 / 32 / 64 (0,3 %), bilance 2e-15, 287 MB, řešení 1,2–1,6 s.
- **Komplikace:** mapa dna má hrany po blocích. Výtok jde jen stěnou ostrova. Boční kontakty se nepočítají. První verze závisela na rozlišení (opraveno).
- **Další krok:** Jan rozhodne, jestli `auto` udělat výchozím a jestli chce přechodový pás kolem prahu 0,05.

### 🧪 Blueprint v3 / E54: klient a server, dohnání nepozorovaného, bilance (2026-11-18 23:15 · `blueprint-studie/scripts/dohnani54/`, `shots/test_dohnani54.txt`)
- **Směr:** Jan (22:52–22:59): vesnice na klientu, výprava na serveru, tedy levně a deterministicky. Tok se spočítá jednou a uloží. Po změně se přepočítá jen po proudu a skončí, jakmile tok sedí. Nepozorovaná oblast se dožene naráz.
- **Zlepšení:** dohnání 60 dní jedním skokem dává **stejný otisk** jako pozorování po dnech (tůň 223 událostí 0,55 s, koryto 511 událostí 0,75 s). Počítají se jen události, ne 5,2 M tiků. Přepočet po výkopu v korytu 128²: **2,6 ms** průměr, max 7,5. Vodní bilance po každém přepočtu sedí na 0.
- **Komplikace:** sediment jde celý do první tůně (bez usazování cestou). Vsak a šířka koryta sdílí perm materiálu.
- **Další krok:** Jan rozhodne o transportu sedimentu a o dvou polích materiálu (`vsak` vs. `kap_bunky`).

### 🧪 Blueprint v3 / E53: plošný tok celými poli (2026-11-18 23:15 · `blueprint-studie/scripts/plosne53/`, shots `53_rozliv.png`, `53_srovnani.png`)
- **Směr:** Jan (22:11–22:26): místo fronty po buňkách průchody přes celé pole. Pravidlo rozlévání ceil(Q / k) celých buněk, mělká voda, vektorové pole jako funkce.
- **Zlepšení:** Janův příklad sedí přesně: přítok 4 → 8 buněk v písku k 0,5, 16 buněk na k 0,25, za 67 průchodů. Málo místa → hladina +1 a přeliv přes břehy. Vyhloubení zúží tok 8 → 6, na žule zůstává 16. Vektorové pole dává stejný průtok řezem při 1× / 2× / 4×.
- **Komplikace:** na herní mapě 64² se rozlévání ani mělká voda za 3000 / 4000 průchodů neustálí (37–44 s). `tok.gd` route trvá 93 ms, změna 2,8 ms. numpy zrychlí krok mělké vody 47 ×, ale průchodů jsou tisíce.
- **Další krok:** Jan rozhodne. Návrh: pro stav ponechat frontu `tok.gd`, šířku ceil(Q / k) dopočítat nad stopou a mělkou vodu použít jen jako vizuál na GPU.

### 🧪 Blueprint v3 / E52: podzemní voda, varianty (2026-11-18 23:20 · `blueprint-studie/scripts/podzemi52/`, shots `52_pamet_cas.png`, `52_vystupy.png`, `52_vodopady.png`)
- **Směr:** Jan (21:14–21:31, 22:40): srovnat slovník, plochá pole, hrubou mřížku 32, funkci nad vrstvami a Darcy (2D i 3D s CG).
- **Zlepšení:** funkce nad vrstvami: **288 MB místo 4002 MB**, řešení **0,6 s místo 155 s**, průsak 2,86 vs. 2,87 l/s. Výsledek je stejný při 16 / 32 / 64. Plochá pole se shodují se základem při 575 MB a 36 s. Vodopád měřený v metrech: 12 / 13 / 19 vodopádů (dřív 12 / 5 / 1).
- **Komplikace:** hrubá mřížka 32 mění výsledek (průsak 0,42 l/s místo 2,87). Darcy 3D na 16 / blok konverguje (1333 iterací, 58 s), ale bez podmínky průsakové plochy vzniká oběh 85 m³/s mezi výchozy. Na 32 / blok by jedno řešení trvalo ~15 min, běh jsem nedokončil.
- **Další krok:** Jan rozhodne mezi `nadrz` a `preliv` a jestli Darcy dělat 2D nad vrstvou. Pak mírnější výškové přechody (zatím nezačato).

### 🧪 Blueprint v3 / E51b: lokální přepočet toku (2026-11-18 22:20 · `blueprint-studie/scripts/voda/tok.gd`, `tools/bench_e51b.gd`)
- **Směr:** Jan (22:09): přepočet po události nesmí projíždět celou mřížku.
- **Zlepšení:** okno se zpracuje jen v obdélníku, pomocná pole se znovu používají a nulují se jen zapsané buňky. Tůně a jejich `pw` se udržují lokálně, odtoky tůní jen ze změněných položek. Na 128² průměr 230 → 9 ms, medián 232 → 4 ms na událost (E51 výkon 5 → 124 událostí/s). Stav i všechny regresní hashe jsou shodné.
- **Komplikace:** maxima 40–100 ms (změna přes velkou tůň daleko po proudu, přepočet podzemního tělesa). Start `route()` je dál plný.
- **Další krok:** E52 podzemí (tělesa po vrstvách místo buněk) zkrátí i přepočet podzemí.

### 🧪 Blueprint v3 / E51: eroze a usazování událostmi (2026-11-18 21:35 · `blueprint-studie/scripts/eroze51/`, shots `51_koryto.png`, `51_tun.png`, `51_hraz.png`)
- **Směr:** Jan (20:18–20:37): materiál má odpočet objemu vody, než ho voda odnese. Rychlost (Manning) rozhoduje erozi vs. usazování. Jedna halda událostí jen pro mokré buňky, lokální přepočet po proudu, kopání odpočet vynuluje. Prahy jsou data ve sdílené tabulce.
- **Zlepšení:** testy VŠE OK (přesný odpočet, kopání a položení nulují, determinismus). Měkké koryto se za 60 dní zahloubí o 6,2 m, tvrdé o 0,5 m. Tůň 28 m³ je napůl zanesená za 30 dní. Písková hráz se za 27 dní prořízne, odtok do podzemí zmizí, po proudu 2,43 → 2,83 l/s. Halda 1 M: 2,6 µs na pop + push, 15 MB.
- **Komplikace:** na mapě 128² jen 5 událostí/s, protože `TOK.update` má globální průchody (~230 ms na událost). Rychlosti jsou odhad, ne kalibrace (koryto je na žule za týdny). V korytu se nic neusazuje a vypuštění tůně nedá vlnu. Horniny 20+ prahy nemají.
- **Další krok:** zlokalizovat `TOK.update` (okno po proudu, inkrementální tůně). Jan rozhodne o rychlostech (prahy, c0) a jestli chce usazování i v korytu.

### 🧪 Blueprint v3 / E50: svět 8 × 8 po 64 × 64 × 256 buňkách (2026-11-18 21:00 · `blueprint-studie/scripts/svet64`, shots `50_svet64_*`)
- **Směr:** Jan (20:04–20:09) chtěl větší běh svet8 (bloky 64 × 64 × 256, ne 256 × 256 bloků) se změřenou každou fází, pamětí a odhadem pro telefon.
- **Zlepšení:** celé generování trvá 516 s na 1 jádře v GDScriptu, z toho:
  - hrubý svět 0,6 s
  - detail 354 s (blok min 2,8 / med 5,3 / max 10,4 s)
  - voda 161 s
  Peak paměti 4,0 GB. 64 × víc buněk stojí jen 23 × víc času. Švy jemných buněk jsou čisté (2,79 % vs. 2,58 % uvnitř). Je hotový GIF fází a izo.
- **Komplikace:** podzemí na jemných buňkách stojí 129 s a 3,4 GB (jedno těleso 9,7 M buněk ve slovnících), voda se celá rozpustí v průsaku. Vodopádů je 1 místo 14, protože pravidlo závisí na rozlišení.
- **Telefon:** C# + 4 vlákna je odhadem ~20 s pro detail. Podzemí musí na pole nebo na hrubší mřížku (32/blok: 17 s, 0,68 GB).
- **Další krok:** Jan rozhodne o rozlišení vody a podzemí a o pravidle vodopádu v metrech. Pak podzemí na pole a vzorkování po úsecích.

### 🧪 Blueprint v3 / E47d: podzemní voda po propustné vrstvě (2026-11-18 20:15 · `blueprint-studie/scripts/voda/podzemi.gd`, shots `47d_*`)
- **Směr:** Jan (20:00): odtok tůně nejde k nejbližšímu okraji, ale po propustné vrstvě. Dutinu zaplní (podzemní jezero). Uzavřená propustná čočka se naplní a přeteče nejnižším výstupem, např. do tůně 4 × 4 nebo pramenem ve svahu. Okraj ostrova = výtok do mlhy.
- **Zlepšení:** 3D podzemní tělesa (propustná hornina, kras, dutina) se plní jako tůně po vrstvách z (události), do nejnižšího výstupu. Testy OK: čočka 38,4 → plná za 38,4 t, pak tůň 4 × 4 za 48 t. Dutina 27 buněk = jezero, pak po vrstvě ke stěně. Uzavřená čočka se naplní a dál nepřijímá.
- **Zlepšení:** ve světě odtok jezera 2,47 l/s jde po vrstvě 54 buněk a vytéká ze stěny ostrova 2,06 l/s. Lokální přepočet je dál shodný s plným (16–18 ms pro pramen).
- **Komplikace:** ve světě sledu 46 pod jezerem není dutina ani uzavřená čočka, proto demo bloky. Těleso u povrchu je obří (15 940 buněk) a plní se jako jedna nádrž (předpoklad spojitých pórů). Změna terénu se do 3D podzemí zatím nepromítá.
- **Další krok:** krasová vyvěračka čeká na Jana. Případně promítat úpravy terénu do 3D buněk podzemí.

### 💡 Nápad: voda z pramenů, uložené koryto, plnění tůní a okraj ostrova (2026-11-18 19:16–19:48, Jan)
- Déšť je jen vizuální a vodu nedává. Voda teče jen z pramenů se stálým průtokem: sníh a vrcholy, styk propustné nad nepropustnou na svahu, krasová vyvěračka.
- Voda teče vygenerovaným korytem. Simuluje se jen při změně terénu u vody, lokálně po proudu, až do ustálení. Pak se uloží nové koryto.
- Plnění tůně: předpočítat objem a čas naplnění po vrstvách výšky (události), žádné periodické tiky.
- Upřesnění 19:33: pramen je zvláštní buňka. Když je uzavřený v dutině, kam voda nemůže, neteče nic (žádný tlak ani prosakování). Po otevření teče znovu.
- Upřesnění 19:48 (schváleno): prohlubeň má propustnost jako odtok za čas. Plní se rychlostí přítok − odtok. Plná posílá odtok podzemím k výstupu (např. vyvěračka ve stěně ostrova → vodopád do mlhy), zbytek přeteče nejnižším okrajem. Odtok ≥ přítok → nenaplní se (ponor). Příklad: 1/t, jáma 8, odtok 0,5 → plná za 16 t.
- Ostrov je plovoucí: voda na okraji mapy přepadá jako vodopád do mlhy a dál se nesimuluje.
- Upřesnění 20:00 (Jan): podzemní voda sleduje propustnou vrstvu. Narazí-li na díru, vytvoří podzemní jezero nebo nádrž. Propustná hornina obklopená nepropustnou se časem naplní a pak přetéká, např. do tůně 4 × 4.

### 💡 Nápad (hypotéza, ne rozhodnutí): ostrov jako základna, dva režimy úprava terénu a prokopání (2026-11-18 17:11–17:20, Jan; 17:20 Jan: „byl to nápad“, studie s vrstvami pokračuje)
- Povrch ostrova zůstává plně upravitelný (blueprint tvaru, kopce, voda, vegetace, cesty), podzemí ostrova je jen pár obecných vrstev bez vzácných surovin.
- Režim úprava terénu: mění povrch, vrstvy pod ním nechává být.
- Režim prokopání: dlaždice se vymění za dlaždici výkopu = vstup do podzemí; těžba probíhá v podzemí / na mapách výprav s plnou geologií (blueprint vrstvy, minerály, rezervoáry, jeskyně).
- Upřesnění 17:17 (Jan): blueprinty na ostrově zůstávají, ale jen tvar a vzhled povrchu, žádné vrstvy hornin. Nížiny = hlína + tráva navrchu; hory = skála + sníh, nebo kámen, nebo tráva.
- Upřesnění 17:18 (Jan): hráč může terén ostrova odebírat i vracet, a to jakýmkoli materiálem, který si natěžil jinde (podzemí, výpravy). Odebraný materiál se vrací do inventáře celý (Jan 17:20).
- Zvažováno: vstup jako budova do mělkého výkopu (může být pozdější vylepšení výkopu – výtah, zpevněná šachta).

### 💡 Nápad: zdroj blueprintů – kopie výřezu mapy z výpravy (2026-11-18 17:23, Jan)
- Na výpravě si hráč označí kus mapy a zkopíruje ho; doma ho vloží do vesnice jako blueprint (tvar povrchu + seed + seznam materiálů/minerálů/vody/vzduchu → rarita).
- Upřesnění 17:24 (Jan): nic se nevyřezává. Mapa výpravy u výřezu předgeneruje jen procentuální data, co by mohlo být v podzemí; blueprint nese tvar povrchu + tato procenta, podzemí se vygeneruje až při vložení doma (napojení na sousedy). Výprava zůstává nedotčená.
- Upřesnění 17:25 (Jan): 2 hráči se stejným výřezem můžou mít jiné složení země – procenta jsou pravděpodobnost, seed podzemí je vlastní pro každou kopii/hráče.

### 💡 Nápad: kombinace hrubé simulace světa (jako DF) a blueprint geologie po dlaždicích (2026-11-18 18:03, Jan)
- Jednou nahrubo vygenerovat svět: terén, biomy, počasí, eroze, řeky.
- Rozřezat na dlaždice; podle biomu a výšky přiřadit typ blueprintu a podmnožinu hornin.
- Podrobnou geologii (vrstvy-funkce, klíny, minerály, dutiny) dopočítat až při potřebě: první dlaždice a od ní rozšiřování s navazováním na sousedy.
- Další krok: malý test 8 × 8 bloků (po GIFech vrstev a běhu toků/eroze).

### 💡 Voda na ostrově: zdroje, koryta, simulace jen při změně, létající ostrov (2026-11-18 19:14–19:31, Jan)
- Strže typicky ~2 m, hloubka proměnná; na některých materiálech se tok ztratí do podzemí (ponor); přes útes = vodopád.
- Déšť je jen vizualizace, vodu nedává. Vodu dávají zdrojové buňky (prameny) se stálým průtokem, tečou vygenerovaným korytem.
- Bez změny koryta se nic nepočítá; při zásahu hráče (odklonění, hráz, výkop) lokální simulace po proudu do ustálení, pak uložit nové koryto.
- Plnění jezírka: předem spočítat objem po výškových vrstvách a časy naplnění z průtoku; aktualizace jen v těch časech (žádný pravidelný tick).
- Pramen = speciální buňka; když je uzavřený v dutině, odkud se voda nemůže šířit, nikam neteče (žádný tlak ani prosakování); po otevření teče znovu (Jan 19:33).
- Propustnost prohlubně (Jan 19:48 schváleno): odtok do podloží = propustnost za čas; plnění = přítok − odtok; čas vrstvy = objem / (přítok − odtok). Po naplnění část teče podzemím (např. k okraji mapy → vývěr ve stěně ostrova → vodopád), zbytek přetéká nejnižším okrajem. Příklad: zdroj 1/t, ďolík 2×2×2 = 8, odtok 0,5 → plný za 16 t, pak 0,5 podzemím + 0,5 přetéká. Odtok ≥ přítok → nenaplní se (ponor).
- Ostrov je létající: voda u okraje mapy přepadne přes hranu jako vodopád do mlhy pod ostrovem, dál se nesimuluje (okraj = odtok).
- Náchylnost k erozi (Jan 20:18): materiál dostane práh = kumulativní objem vody, který musí protéct buňkou nebo po ní, aby ji odplavil. Řešeno jako odpočet času z průtoku (událost, žádný tick); vykopání nebo položení buňky odpočet vynuluje.
- Usazování (Jan 20:20): v tůních, kde voda neproudí, se materiál usazuje. Odplavení i usazení závisí na rychlosti proudění (práh rychlosti pro odplavení a pro usazení podle materiálu); časy předpočítané z průtoku jako události.
- Rozhodnutí Jan 21:14: podzemní voda může běžet na hrubší mřížce (ve svet64 32 na blok: 23 s, špička 0,7 GB místo 4 GB); povrchová voda zůstává v plném rozlišení.


### 🧪 Generátor V1 krok 3b: útvary jen v hostitelské hornině (A1) a šum mocnosti podle horniny (A10) (2026-11-26 · `gen-v1-krok03b-hostitele-sum`, shots `shots/krok03b/`)
- Jan 2026-11-26 schválil A1 a A10 jako doplněk kroku 3. 07:59 přerušeno (přechod prototypů na C#); v 8:04 Jan schválil doporučení a ukotvení středu dómu se dokončilo v GDScriptu. PROP: `docs/sjednoceni/reporty/krok03b-prop.md`.
- A1: po zapnutí 0 buněk útvarů v nehostiteli (před 85–105 tis. na řadu bloků); v ornici/písku byla před jen 1 buňka, skutečná chyba byl skarn a dóm v krystaliniku.

### ✅ Generátor V1 krok 3b: rozhodnutí Jana 8:04 a ukotvení středu dómu do pásma sedimentů (2026-11-26 8:12 · `gen-v1-krok03b-hostitele-sum`, shot `shots/krok03b/a1_rez_dom_pred_po.png`)
- Jan 8:04 souhlasil: zvětralý jíl a spraš zůstanou v `nikdy`; skarn jen v karbonátech a vápnitých metamorfitech (menší objem OK); střed dómu (sůl) do sedimentů; tabulka šumu je výchozí (doladí se podle vzhledu); `V1_PRES` zatím beze změny.
- Dóm po ukotvení: 89 125 buněk v 9 blocích (90 % objemu před A1, 2,2× proti starému středu s A1 40 230), 0 v nehostiteli. Původní testy kroku 3: 0 chyb. Determinismus dvou procesů: `bbdc0afa877d6c2e` (4 718 592 buněk).

### 🧪 Generátor V1 krok 4: podzemní voda a prameny jako funkce světa, první kód v C# (2026-11-26 8:40 · větev `gen-v1-krok04-podzemni-voda`, `cs/Willage.Gen/`, `godot-prototyp/scripts/cs/`, shots `shots/krok04/`)
- **Směr:** čistá C# knihovna (bez Godotu) + Godot .NET fasáda; geologie kroků 1–3 zůstává v GDScriptu a čte se mostem `GeologieGd`. Hladina = tlumená kopie reliéfu (vážený průměr povrchu na světové mřížce 8 m, R 48 m, d₀ 1,5 m, zesílení údolí β 1), profil sloupce (volná, zavěšená, sevřená voda), prameny ze seedu po buňkách 32 m, výkon pramene podle 1.8 (jednoduchý / tlakový), artéská voda z výchozu stejné horniny do 192 m. Kontrakty Willage_Dev zrcadlené jen pro čtení.
- **Zlepšení:** 29/29 jednotkových testů, 0 chyb na funkci světa, švy 0 neshod, hladina nikde nad povrchem, 8 pramenů na 3 × 3, artéská voda ano, otisk `f19006126c4b12a7` ve 3 procesech. C# část bloku ~0,1 s.
- **Komplikace:** 99,6 % času je most do GDScriptu (7,3 ms na sloupec, blok s profily 30 s). Bez β 0 pramenů; 420 z 618 artéských případů je ve slupkách sopky. Není to řešič E67.
- **Další krok:** otázky pro Jana v `docs/sjednoceni/reporty/krok04.md`; schválení kroku.

### 🧪 Generátor V1 krok 5 (nové pořadí): port geologie kroků 1–3 do C# s opravami z kroku 4 (2026-11-26 9:27 · větev `gen-v1-krok04b-geologie-cs`, `cs/Willage.Gen/{Sum,Svet,Geologie}/`, PROP `docs/sjednoceni/reporty/krok05-prop.md`, obrázek `docs/sjednoceni/reporty/krok05/rez_sev_mince.png`)
- **Směr:** Jan 8:48 (rozhodnutí 6 ke kroku 4) a 9:06 (nové pořadí). `svet_fn.gd`, `geo_vrstvy.gd`, `utvary.gd`, `sum_hornin.gd`, `hostitele_utvaru.gd` převedené do malých C# tříd; FastNoiseLite 1.1.0 (stejná verze jako v Godotu 4.7.2) s obalem, který napodobí Godot (float souřadnice, samostatná doménová deformace). Data beze změny. `GeologieCs : IGeologie`, most `GeologieGd` jen reference. Opravy za přepínači (výchozí zap.): nitro sopky nepropustné (`SopkaNepropustna`), spojitá mince E82 přes šev (`P82PrechodM` 32 m); hustota pramenů jen parametry (čtverec, pravděpodobnost), výchozí beze změny.
- **Zlepšení:** bitová shoda s GDScriptem: 3 600 bodů povrchu/biomu/hornin, otisk kroku 3 `bbdc0afa877d6c2e` (4 718 592 buněk), 4 segmenty 8 m po 0,25 m, otisk vody bloku 14,14 `f19006126c4b12a7`. Čas: krok 3 (3 × 3, 2 m / 1 m) 2,6 s proti 128 s (≈ 49×), segment 8 m 0,08–0,33 s proti 3,1–8,1 s (10–100×), krok 4 blok s profily 1,0 s proti ~30 s. Šev s různou mincí: rozdílné buňky mezi sousedními sloupci 30,8 → 2,6 (uvnitř bloku 3,8), skok vápence průměr 8,2 m → 0,24 m. Sopka: sevřených vrstev v nitru 29 044 → 0 a 32 554 → 26. Determinismus 2 procesů: s opravami `c8eeb7964d1ddd85` (krok 3) a `add94931c6922f9c` (voda). Testy 44/44.
- **Komplikace:** cache výšky středu útvaru (`_zs`, klíč 0,25 m) dělá výsledek teoreticky závislý na pořadí dotazů (ve 3 × 3 0 kolizí). Blok 128 m po 0,25 m trvá 18,5 s na jednom vlákně (krok 3 není paralelní, instance není vláknově bezpečná). Nepřenesené volby, které výchozí svět nepoužívá: `biom_velke_oblasti`, `klima=ze_seedu`.
- **Rozhodnutí Jana 9:32 (zapracováno 9:36):** prameny 24 m / 0,6 → 18 na 3 × 3; mince 32 m beze změny; keš středu útvaru s přesným klíčem (otisky beze změny, 0 kolizí); paralelní 0,25 m: blok 18,9 s (1 vlákno) → 2,6 s (8 vláken), otisk `ce6d906313af513f` stejný při 1/2/4/8 vláknech. Voda 14,14 nově `7714d1a1d34e00ad`. Testy 49/49.
- **Další krok:** merge do main převezme Willage-backend; pak krok 6 (eroze světa).

### 🧪 Generátor V1 krok 6 (nové pořadí): eroze světa v C# – hrubá mapa planety, toky, vodníci (2026-11-26 9:50 · větev `gen-v1-krok06-eroze-sveta`, `cs/Willage.Gen/Eroze/`, PROP `docs/sjednoceni/reporty/krok06-prop.md`, shots `godot-prototyp/shots/krok06/`)
- **Směr:** Jan 9:08–9:11 (plán 04, krok 6) a 9:35. Planeta = torus 31 360 × 15 616 m (parametr); periodický podklad = povrch světa s prolnutím u švu (pás 512 m). Odtok = nejnižší 2 % buněk, priority-flood [20], D8 [86], akumulace × srážky, stream power implicitně (Braun & Willett [85], m 0,5, n 1, 20 × 1000 let, max 20 m). Jemný detail = funkce (E bilineárně + koryto w ∝ Q^0,5, d ∝ Q^0,4 [88]). Uložení WGER v1 + klíč keše SHA-256. Vodníci = prameny toků v kopcích, druh pramene `Vodnik`. Eroze i vodníci za přepínačem, výchozí vypnuto.
- **Zlepšení:** 32 m: 5,1 s (8 vl.) / 5,8 s (1 vl.), ~200 MB, soubor 3,5 MB; 16 m: 21 s / 23,5 s, 527 MB. Otisk mapy stejný na 1/8 vláknech, ve 2 procesech i po načtení (`779c6542f74b8fd8` / `bb14220287472c9a`). Periodicita přesná (10⁻¹² m), skok přes šev menší než běžný krok. 555 toků (medián 245 m, max 3,1 km), 189 vodníků (Q medián 2,8 l/s). Vypnuto → otisky krok 3 `c8eeb7964d1ddd85` a voda 14,14 `7714d1a1d34e00ad` beze změny. Testy 61/61.
- **Komplikace:** toky krátké – svět nemá velkorozměrový sklon, odtoky rozeseté → mnoho malých povodí (max 4 km²). Zapnutá eroze mění otisky a v bloku 14,14 zmizí oba prameny. Bilineární E dělá v detailu „hvězdy“; koryta při ≤ 41 l/s mělká. 16 m nad cílem paměti 500 MB. Planeta má jen 2 sopky. Godot adaptér zatím ne.
- **Další krok:** otázky pro Jana v PROP (moře/odtok, 32 vs 16 m, přepínač, vodníci, interpolace); schválení kroku.

### 🧪 Generátor V1 krok 6b: moře kolem švu, sklon kontinentu, jezera a pánve, prameny na erodovaném povrchu (2026-11-26 10:18 · větev `gen-v1-krok06b-more-sklon`, `cs/Willage.Gen/{Svet,Eroze,Voda}/`, `data/v1/more_v1.json`, PROP `docs/sjednoceni/reporty/krok06b-prop.md`, shots `godot-prototyp/shots/krok06b/`)
- **Směr:** Jan 9:59, 10:03, 10:11, 10:12. Moře v pásu kolem švu torusu, podíl 30 % ± 5 p. b. ze seedu (šířka pásu z podílu, střed pásu automaticky: šev i pás prolnutí v moři, start na pevnině), hloubka 25 m, sklon 2 ‰ od 1,4 km za pobřežím. Odtok eroze = moře. Jezera = vyplněné prohlubně (hladina = vyplnění, WGER v2). Velké pánve za přepínačem. Parametry v `more_v1.json`, v klíči keše. Hladina podzemní vody sleduje erozi. Catmull-Rom místo bilineáru. Přepínače moře/pánve/eroze výchozí vypnuto.
- **Zlepšení:** řeky max 14,6 km (dříve 3,3), 17 > 5 km, povodí do 33 km² (8 seedů: max 13–18 km, povodí 24–52 km²). Skutečné moře 24–32 % (seed 49: 30,2 %). S pánvemi 4 velká jezera 1,9–3,2 km², bez nich 0 (největší 0,66 km²). Start svět s mořem beze změny (`c8eeb7964d1ddd85`, `7714d1a1d34e00ad`). Se zapnutou erozí prameny nezmizí (18 → 20 ve 3 × 3). Hvězdy pryč (skok gradientu 0,58 → 0,04). Determinismus 1 = 8 vláken, 2 procesy. 5–6 s, ~220 MB. Testy 70/70.
- **Komplikace:** skutečné moře o 1,5–2 p. b. pod cílem (ostrovy). Pánve zkracují řeky (končí v jezerech). V 14,14 se jeden pramen posune o 2 m do 13,14. Rezerva pro start jen 2 × 40 m. Godot adaptér zatím ne.
- **Další krok:** otázky pro Jana v PROP (korekce podílu moře, co zapnout výchozí, pánve, tvar pobřeží); schválení.

### 🧪 Generátor V1 krok 6c: nepravidelné kontinenty z periodické masky, konfigurace „vše zapnuto“ (2026-11-26 10:45 · větev `gen-v1-krok06c-kontinenty`, `cs/Willage.Gen/Svet/{PeriodickySum,MaskaPevniny,MoreSklon}.cs`, `Eroze/{KonfiguraceSveta,Oblasti}.cs`, `data/v1/more_v1.json`, PROP `docs/sjednoceni/reporty/krok06c-prop.md`, shots `godot-prototyp/shots/krok06c/`)
- **Směr:** Jan 10:25. Obdélník 6b nahrazen maskou pevniny na torusu: Voronoi 2–4 kontinentů (počet ze seedu, hranice buněk na švu) + periodický Fourierův šum (členitost) + domain warp; práh z histogramu = cílový podíl moře 30 % ± 5 p. b.; šev v moři, start 3 × 3 na pevnině beze změny, sklon od pobřeží. Přepínač `VseKrok06` (moře, sklon, pánve, eroze, vodníci), výchozí vypnuto.
- **Zlepšení:** nepravidelné pobřeží, 1–3 samostatné pevniny (2–4 středy), 3–12 ostrovů; moře cíl − skutečnost −0,6 až −1,1 p. b. (6b −1,5 až −2); řeky max 9–18 km; start otisky beze změny s mořem (krok 3 c8eeb7964d1ddd85, voda 7714d1a1d34e00ad); vše zapnuto krok 3 f237940e2f749147, voda bbdd487c64daf6b7; mapa 5–6 s, ≤ 219 MB, deterministická; testy 80/80.
- **Komplikace:** Gaussovy hroudy kontinentů nefungovaly (slité, děravé vnitrozemí, moře jen u švu) → Voronoi. Ve 4 z 10 seedů spojí kontinenty šíje; ostrovy malé (< 2 km²); u švu místy rovné pobřeží; `more_v1.json` je v klíči keše i bez moře.
- **Další krok:** otázky pro Jana v PROP (šíje, ostrovy, korekce prahu, pobřeží u švu, výchozí vše zapnuto); schválení.

### 🧪 Generátor V1 krok 6d: ostrovy v průlivech, zvlněný šev, vše zapnuto výchozí, řez pobřeží (2026-11-26 11:08 · větev `gen-v1-krok06d-upravy`, `cs/Willage.Gen/Svet/{MaskaPevniny,ParametrySveta}.cs`, `data/v1/more_v1.json`, PROP `docs/sjednoceni/reporty/krok06d-prop.md`, shots `godot-prototyp/shots/krok06d/`)
- **Směr:** Jan 10:51 + 10:54. Šíje ponechány; ostrovy v průlivech (parametry počet/poloměr/výška); okraj pásu švu zvlněn šumem (šev v moři); `more_v1.json` v klíči jen s mořem; `VseKrok06` výchozí zapnuto, výchozí hodnoty C# = JSON; kompenzace prahu moře vynechána (Jan 10:54). Nástroj `eroze rez` – svislý řez 0,25 m.
- **Zlepšení:** pobřeží u švu zvlněné; nové výchozí otisky startu: bez eroze beze změny (krok 3 c8eeb7964d1ddd85, voda 7714d1a1d34e00ad), s erozí krok 3 0f66c994ddb2c77b, voda a48305922c8c47a8, mapa 08e6ca036c3e2322 (golden); 10 seedů: moře −0,4 až −0,7 p. b., řeky max 10–15 km, mapa 5–6 s, deterministická; testy 89/89.
- **Komplikace:** ostrovy v průlivech jen 0–2 na seed a malé (průlivy ~1 km); zvlnění 900 m bere moře průlivům → víc šíjí (samostatné pevniny 1–2). Řez ukázal, že podzemní voda o moři neví a mořské dno nemá sedimenty.
- **Další krok:** otázky v PROP (zvlnění 400/900 m, ostrovy, hladina podzemní vody u moře, mořské dno); merge 06 → 06d do main.

### 🧪 Generátor V1 krok 6e: moře 35 %, hladina podzemní vody u moře, zvlnění švu jako ladící parametr (2026-11-26 11:45 · větev `gen-v1-krok06e-doladeni`, `cs/Willage.Gen/{Svet,Voda,Geologie}/`, `data/v1/{more,voda}_v1.json`, PROP `docs/sjednoceni/reporty/krok06e-prop.md`, shots `godot-prototyp/shots/krok06e/`)
- **Směr:** Jan 11:15 + 11:22. Zvlnění švu 400 m (parametry `SevZvlneniM`, `SevZvlneniLambdaMinM/MaxM` v `more_v1.json`, v klíči); výchozí podíl moře 35 %; hladina podzemní vody = 60 m u moře a v moři, přechod 600 m (`HladinaPrechodM`); rozhodnutí 6–6e a nové pořadí (klima a biomy, předherní editor světa) do plánu 04 na větvi `docs-plan04-krok06e`.
- **Zlepšení:** samostatné pevniny ≥ 2 v 9 z 10 seedů (dříve 3 z 10), ostrovy v průlivech 22 na 10 seedů (dříve 5); moře skutečné o 0,6–0,9 p. b. pod cílem; start beze změny bez eroze (krok 3 c8eeb7964d1ddd85, voda 7714d1a1d34e00ad), s erozí krok 3 9f32311e046f8b6a, voda 8e239a68c6d01be0, mapa 800d420bb00047de; 5–6 s, ≤ 221 MB, deterministické; testy 100/100.
- **Komplikace:** moře je 155–680 m od startu → vazba hladiny na moře měnila start (18 → 2 prameny), proto ochrana startu pro vodu. Hladina 60 m vodorovně u pobřeží: u strmých břehů hluboko pod povrchem, u pozvolných se může přiblížit povrchu (neměřeno).
- **TODO:** mořské usazeniny na dně spolu s náplavy a deltami (samostatný krok).
- **Další krok:** schválení; merge 06e (a docs větve) do main dělá Willage-backend.

### 🧪 Generátor V1 krok 6f: hladina podzemní vody jen v pásu 5 m od břehu (2026-11-26 11:44 · větev `gen-v1-krok06f-hladina-breh`, `cs/Willage.Gen/{Voda,Svet,Geologie}/`, `data/v1/voda_v1.json`, PROP `docs/sjednoceni/reporty/krok06f-prop.md`, shots `godot-prototyp/shots/krok06f/`)
- **Směr:** Jan 11:33–11:34. Přechod na hladinu moře 60 m jen v pásu `HladinaPrechodM` = 5 m od břehu, dál původní spád (krok 4). Výjimka startu odstraněna (start je stovky metrů od moře).
- **Zlepšení:** otisky startu beze změny proti 6e (krok 3 c8eeb7964d1ddd85 / 9f32311e046f8b6a, voda 7714d1a1d34e00ad / 8e239a68c6d01be0, prameny 18 / 20); golden mapy 800d420bb00047de; testy main 100/100, větev 104/104.
- **Komplikace:** mřížka vzdálenosti 64 m (sklon) nestačí na pás 5 m → u pobřeží se vzdálenost pro hladinu počítá z masky po 1 m.
- **Další krok:** schválení; merge do main dělá Willage-backend.

### 🧪 Generátor V1 krok 6g: oprava hladiny u břehu (2026-11-26 12:14 · větev `gen-v1-krok06g-oprava-hladiny`, `cs/Willage.Gen/{Svet,Geologie,Voda}/`, PROP `docs/sjednoceni/reporty/krok06g-prop.md`, shots `godot-prototyp/shots/krok06g/`)
- **Směr:** Jan 11:55 / 11:57 a upřesnění: hladina moře jen v pásu 5 m od břehu, pak se napojí terénní voda; kde terénní voda není, čáru 60 m dál nekreslit (žádný fallback).
- **Zlepšení:** vzdálenost k moři pro hladinu podle `JeMore`, ne podle k = 0,5. Řez `shots/krok06g/rez_pobrezi_100m.png`: na strmém pobřeží hladina stoupá se spádem (~78 m), ne vodorovných 60 m. Otisky startu beze změny (krok 3 c8eeb7964d1ddd85 / 9f32311e046f8b6a, voda 7714d1a1d34e00ad / 8e239a68c6d01be0, prameny 18 / 20); golden mapy 800d420bb00047de; testy main 104/104, větev 110/110.
- **Komplikace:** mezi skutečným břehem a vrstevnicí k = 0,5 je 38–74 m pevniny (strmé: v úseku 100 m k nedosáhne 0,5). Dva ještě mírnější řezy jsem do shots nedával (jeden skoro vodorovný, druhý s prohlubní h0).
- **Další krok:** schválení; merge do main dělá Willage-backend.

### 🧪 Generátor V1: koeficient průsaku (těsnost), zapínatelný (2026-11-26 12:36 · větev `gen-v1-prusak-koeficient`, `cs/Willage.Gen/{Materialy,Voda/Prusak}/`, PROP `docs/sjednoceni/reporty/prusak-koef-prop.md`, shots `godot-prototyp/shots/prusak/`)
- **Směr:** Jan 12:19 / 12:21: koeficient 0–255 jako bajt (255 propustné, 0 těsné), voda po bloku se násobí koeficientem, výchozí vypnuto; pro podvodní stavby a průsak do vykopaných prostor.
- **Zlepšení:** tabulka bajtů z prusak_v1.json (písek 178, jíl 13, žula 0, štěrk 255), útlum celočíselně v Q24 (bitově shodný), plnění dutiny 2 × 2 m pod hladinou 60 m: 10 bloků písku 198 l/h místo 7200 l/h (1,9 dne místo 1,3 h do 50 %). Otisky seed 49 stejné vypnuto i zapnuto; testy main 110/110, větev 135/135.
- **Komplikace:** zaokrouhlení na nejbližší nechalo koeficienty ≥ 128 uvíznout na 1 LSB, proto zaokrouhlení dolů. Násobení po blocích je přísnější než sériový Darcy u tlustých vrstev. Žula a jíl jsou těsné už přes K z katalogu.
- **Další krok:** schválení; napojit na vykopané prostory; merge do main dělá Willage-backend.

### 🧪 Generátor V1 krok 7: klima a biomy (2026-11-26 12:45 · větev `gen-v1-krok07-klima-biomy`, `cs/Willage.Gen/Klima/`, PROP `docs/sjednoceni/reporty/krok07-prop.md`, shots `godot-prototyp/shots/krok07/`)
- **Směr:** plán 04 krok 7 (Jan 11:06 / 11:15): teplotní pásma, srážky se stínem, pouště, klima planety; Jan 12:26: klima mění jen dnešní vodu, eroze zůstává jako pozůstatek.
- **Zlepšení:** šířka a teplota na torusu, vlhkost nesená větrnými pásy (srážkový stín návětří 1,3× / závětří 0,66× základu), odtok podle Turca, 10 klimatických biomů (Whittaker + Köppenova mez), aktivní a suchá koryta, vodníci a prameny podle odtoku. Za přepínačem `KlimaKrok07` (vyp); vyp = otisky beze změny, zap = stejná mapa eroze i geologie, jiná voda (904afe6c9e9c03d6, vodníků 92 → 84). Testy main 110/110, větev 141/141.
- **Komplikace:** hladká šířka (1 − cos)/2 dala 29 % tundry → lineární šířka; skok srážek na hranicích pásů → přechod 4°; dva průchody nestačily na periodické řešení → do ustálení. Na ledové planetě teče víc než ve stepi (chybí zamrzání).
- **Další krok:** schválení; merge do main dělá Willage-backend.

### 🧪 Generátor V1: pobřežní pás z koeficientu průsaku, horizont 30 dnů, tlak (2026-11-26 13:08 · větev `gen-v1-prusak-pobrezi`, `cs/Willage.Gen/Voda/Prusak/{PrusakDosah,PobrezniPas}.cs`, PROP `docs/sjednoceni/reporty/prusak-pobrezi-prop.md`, shots `godot-prototyp/shots/prusak-pobrezi/`)
- **Směr:** Jan 12:35–12:39: šířka pásu mořské hladiny místo konstanty 5 m z materiálů u břehu; šířka = dosah průsaku za 30 dnů (ladící horizont); průsak roste s tlakem (rozdíl hladin); vše za přepínačem, výchozí vypnuto.
- **Zlepšení:** `PrusakPobrezi` (výchozí false). Štěrk strop 16 m, písek 1,6–3,6 m podle spádu (2,65 m při 50 ‰), spraš a zvětralé horniny desetiny metru, jíl a žula 0; bez koeficientu by písek dosáhl stropu. Tlak i v modelu dutiny (spád = Δh / tloušťka). Vypnuto: otisky bloků u pobřeží (seedy 49, 1, 2, 3) shodné s main, start 3 × 3 beze změny i zapnuto; testy main 110/110, větev 165/165.
- **Komplikace:** pás je na většině břehů užší než 5 m (62 % břehů < 0,01 m); vápence vycházejí těsně (K matrice), ač jsou krasové; štěrkový břeh v seedech 49, 1, 2, 3 není.
- **Další krok:** schválení; rozhodnout kras a výchozí hodnoty; merge do main dělá Willage-backend.

### 🧪 Generátor V1 krok 7b: klimatická pásma, oázy, klima výchozí zapnuto (2026-11-26 13:20 · větev `gen-v1-krok07b-pasma`, `cs/Willage.Gen/Klima/`, PROP `docs/sjednoceni/reporty/krok07b-prop.md`, shots `godot-prototyp/shots/krok07b/`)
- **Směr:** Jan 12:47 / 12:49: klima výchozí zapnuto, mírná planeta většinou mírná přes předdefinovaná konfigurovatelná pásma (tropy, subtropy, mírné, chladné, polární; šířka a teploty laditelné, každé jde vypnout, zbylá vyplní planetu poměrně), gradient 0,05 °C/m zůstává, vítr jen po pásech, oázy v pouštích, reliéf eroze se klimatem nemění, zamrzání později.
- **Zlepšení:** pásma v `klima_v1.json` s plynulým přechodem 400 m, mírná planeta: mírný les 87–92 %, tajga 5–6 %, poušť 0 %. Oázy (pravděpodobnost úměrná podílu pouště v buňce): na pouštní planetě 71. Otisky: `Krok5()` a `Krok06()` staré, nový výchozí voda 14,14 377a8210f82c856a (21 pramenů, 86 vodníků). Testy main 110, větev 156.
- **Komplikace:** první kalibrace srážek moc vlhká (w 1,27) nebo moc suchá (0,54), zvoleno 800 mm; oázy nejdřív nezávislé na ploše pouště (0,77/km² na stepi) → úměrně podílu pouště.
- **Další krok:** schválení; merge do main dělá Willage-backend.


### 🧪 Generátor V1: puklinová propustnost krasu a sloučení průsaku do main s klimatem 7/7b (2026-11-26 13:28 · větev `gen-v1-prusak-merge`, `prusak_v1.json` pole `pukliny`, PROP `docs/sjednoceni/reporty/prusak-kras-prop.md`, shots `godot-prototyp/shots/prusak-kras/`)
- **Směr:** Jan 13:05: vápence a dolomit dostanou puklinovou propustnost (pás jako písek, 1,5–3,5 m), data v JSON, za stávajícími přepínači; sloučit průsak do aktuálního mainu (klima 7/7b).
- **Zlepšení:** efektivní K = matrice + 1e-4 m/s, koeficient 178, porozita 350 ‰ pro cave_limestone, deep_limestone, dolomite, limestone_outcrop. Na seedu 49 se šířka 1–3 m zvedla z 13 % na 63 % břehů (polovina pobřeží se změnila). Vypnuto: otisky = main (voda 377a8210f82c856a, 21 pramenů, 86 vodníků). Testy main 156/156, větev 228/228.
- **Komplikace:** sádrovec a sůl zůstávají těsné (nejsou uhličitany). Porozita 350 ‰ je „písková“, ne puklinová – jinak by pás dojel na strop 16 m. limestone_outcrop se na břehu skoro nevyskytuje.
- **Další krok:** schválení; merge do main dělá Willage-backend.

### 💡 TODO: náplavy a delty jako samostatný krok po kroku 6b (2026-11-26 9:59, Jan, bod 7)
- **Doplněno 2026-11-26 11:15 (Jan, 6e):** součástí stejného kroku i **mořské usazeniny na dně moře** (sedimenty pod mořem, dnes dno = stejné vrstvy jako pevnina).
- Eroze kroku 6 jen odebírá. Náplavy (ukládání v jezerech a nivách) a delty u ústí do moře jako samostatný krok: stream power s depozicí (FastScape / Yuan et al.), ukládání do mapy WGER a do geologie jako nová vrstva.

## 3 Rozlišení bloku

### 🧪 Nastavitelné rozlišení, test 32 × 32 × 64 s buňkou 0,5³ (2026-11-17 11:50 · `--res-test`)
- **Směr:** generátor počítá ve fyzických jednotkách, rozlišení a velikost buňky jsou parametry (`--res-xy`, `--res-z`, `--cell-xy`, `--cell-z`).
- **Zlepšení:** výrazně jemnější tvar se stejným reliéfem; dá se ladit jakákoli kombinace.
- **Komplikace:** generování asi 4× pomalejší, mesh asi 3×, 2,3× víc trojúhelníků; vegetace v testu chybí; generátor a mesher jsou kopie, které se musí udržovat souběžně s originálem.

### 💡 Nápad: proporční svět – výška ~3000 m (hora ~1000 m, podzemí ~2000 m), postava ~2 m (2026-11-18 18:35–18:53, Jan)
- Úvaha 256 → 1024 buněk výšky; pak cíl: hora 1000 m = 2000 buněk (0,5 m), podzemí ~2000 m, postava 4 buňky.
- Šířka se upraví taky: hora ~1000 m s „malou“ základnou ~2000 m (sklon ~45 °).
- Návrh: vrstvy dál jako funkce v metrech; blok dělit na kousky (sekce) i do výšky i do šířky (např. 16³), počítat/ukládat jen kousky u povrchu, postavy a výkopů, jednolité kousky jako 1 číslo, zdálky jen hrubý povrch (LOD). Hora = víc bloků (např. 16 × 16 bloků po 128 m).
- Návrh 18:57: blok vesnice 128 × 128 m (256 × 256 buněk), uvnitř kousky 32³; hora 1000 m ≈ 16 × 16 bloků (spíš na výpravy), ve vesnici kopce do ~100–200 m. Jan 18:58: líbí se, ale ještě se rozhodne.
- Jan 18:59: tento algoritmus a princip (funkce + kousky na vyžádání) se použije pro svět výprav, dost velký pro víc hráčů najednou (stejné funkce = stejný terén pro všechny, ukládají se jen změny).
- Otevřené: velikost bloku v metrech. Ověřit po testu 8 × 8 na vysokém sloupci.
- Požadavek Jana 20:07: hra má běžet i na telefonech; Jan 20:09: generování zatím primárně na klientovi (i na telefonu), server ukládá a validuje, menší dosah detailu + LOD, jednodušší vzhled, voda jen animace podle časů, Godot Compatibility renderer; cíl střední telefon 30 FPS.

## 4 Skála

### ✅ C: souvislý povrch přes voxely, Surface Nets (2026-11-17 12:10 · `skala-studie/`)
- **Směr:** tvar vychází jen z propojení buněk: jedna buňka = kámen, shluk = balvan, souvislá vrstva = skála (Janovo pravidlo).
- **Zlepšení:** pravidlo platí bez výjimek a vypadá to nejvíc jako skála.
- **Komplikace:** hladký povrch nemá přesné hrany buněk, proto bude při kopání potřeba zvýraznit buňku a vybírat ji podle voxelu.
- **Rozhodnutí:** Jan zvolil cestu C.

### ✅ C jen u povrchu (2026-11-17 12:40 · `scripts/rock_volume.gd`)
- **Směr:** Janův nápad: počítat jen buňky sousedící s povrchem, vnitřek nechat v 3D poli. Sloupcové bitové masky najdou smíšená místa 2 × 2 × 2 a šum se počítá jen tam.
- **Zlepšení:** celý blok 32 × 32 × 64: 7 021 ms → 983 ms (93 tisíc trojúhelníků); šum se počítá v 9 % vzorků, u povrchu je 15 % plných buněk.
- **Komplikace:** zbytek času je režie GDScriptu (s plnou mezipamětí pořád 541 ms).

### ✅ Přepočet po chuncích 8³ při kopání (2026-11-17 12:40)
- **Směr:** úprava buňky zneplatní okolí ±2 buňky a přestaví jen dotčené chunky.
- **Zlepšení:** 29 ms na úpravu (max 52 ms), švy mezi chunky sedí.
- **Komplikace:** úprava u hranice chunku přestaví 3–4 chunky. První testovací místo leželo na úzké římse, kde díra nebyla vidět (opraveno výběrem rovné plochy).

### 🧪 Zjednodušená verze pro vzdálené bloky (LOD) (2026-11-17 12:40)
- **Směr:** 1 vzorek na buňku místo jemného vzorkování.
- **Zlepšení:** 4× méně trojúhelníků (22 762), 274 ms v GDScriptu, 9–15 ms v C#.

### Další krok pro skálu
Godot .NET (nebo GDExtension) a stavba chunků ve vlákně, napojení bloků na sousedy (teď mají hranu rovně uříznutou jako diorama), zvýraznění a výběr buňky pro kopání, travnaté schůdky na hranách teras.

## 5 Tráva a vegetace

### ✅ A: vrstvená „srst“, shell texturing (2026-11-17 12:18 · `trava-studie/`)
- **Směr:** vysoká tráva 0,15 a nízká 0,05 hrany buňky, 24 vrstev v jednom meshi, vítr ze šumu.
- **Zlepšení:** hustá jako koberec, z dálky velmi levná (48 trojúhelníků na plochu 10 × 10), v nízké trávě čistá učesaná stopa.
- **Komplikace:** z blízka drahá (každý pixel se kreslí 24×), z dálky je potřeba méně vrstev (8–12).
- **Rozhodnutí:** Jan: A jako základ.
- **Zpětná vazba (12:47):** Jan o A i B: „Tahle tráva vypadá jako mech.“ Z pohledu kamery a ve výškách 0,15 / 0,05 splývá v jemný zrnitý povrch. Proto vznikly zkoušky A2 a C níže.

### 🧪 A2: řidší „koberec“, shell texturing (2026-11-17 12:58 · `trava-studie/`, záhon A2)
- **Směr:** stejný shell jako A, ale méně vláken (15 a 20 na jednotku místo 34 a 46). Vlákna jsou tlustší a skoro válcová, 20 % míst zůstává prázdných a mezi nimi prosvítá tmavý podklad. Nastavuje se `carpet_*`.
- **Zlepšení:** čitelná vlákna jako vlas koberce nebo plyš, pořád 48 trojúhelníků a stejně levné jako A (~40 ms celek, softwarově). Rozhrnutí tvoří výraznou učesanou stopu.
- **Komplikace:** z dálky působí tmavě a zrnitě a víc jako koberec než tráva. Zblízka je drahé stejně jako A (fill-rate).

### ✅ C: trsy z prototypu jako hustá instancovaná tráva, schváleno Janem 13:05 pro louky (2026-11-17 12:58 · `trava-studie/`, záhon C)
- **Směr:** algoritmus B (instance MultiMesh, vítr, ohyb ze stopy), ale místo stébel se použijí trsy z veg-v2 [18] (trs trávy, 3 % suché trávy, kvítky). Hustota je 24 trsů na buňku ve vysoké a 50 v nízké trávě, prototyp veg-v2 má 0,45 trsu na buňku (53× a 110× víc). Výška trsů je 0,30 a 0,12 × hrana buňky.
- **Zlepšení:** jediná varianta, která z dálky i zblízka čte jako tráva nebo louka v kawaii stylu. Je nejlevnější: 3 738 instancí a 22,7 tisíce trojúhelníků (~30 ms celek i detail, softwarově) proti B se 72 500 instancemi. Rozhrnutí je ve vysoké trávě dobře vidět.
- **Komplikace:** stopa v nízké trávě je slabá. Mezi trsy prosvítá podklad, takže to není hustý koberec. Výšky 0,15 a 0,05 ze zadání musely jít nahoru, jinak trsy zase splývají v mech.
- **Další krok:** Jan vybere mezi A, A2 a C, případně kombinaci C nad A2 jako podkladem.

### ✅ Tráva C zapojená do hlavního prototypu (2026-11-17 13:40 · `godot-prototyp/`, záloha `cp13-pred-trava-C-1313.tgz`)
- **Směr:** Jan 13:05: „Aktuální stav můžeš aplikovat do hlavního modelu“, studie `trava-studie/` zůstává jako samostatná větev pro ladění vegetace. Kód varianty C (trsy, kvítky, shader, stopa) je přenesený do `godot-prototyp/` (`scripts/grass*.gd`, `grass_tuft.gdshader`). Tráva roste na každém travnatém povrchu mimo stavby a cesty. Vysoká a nízká tráva jsou ve skvrnách podle šumu ze seedu bloku, podíl vysoké podle receptu (louka 0,55 … písčina 0,15). Květiny a suchá tráva z dat vegetace používají stejný shader, takže sdílí vítr i stopu. Všechny výšky, hustoty, vítr a stopa jdou nastavit (`--grass.klic=hodnota`).
- **Zlepšení:** ostrov poprvé vypadá jako louka a ne jako zelená plocha s jednotlivými trsy. Data vegetace, rarita, vektory i delta zůstávají beze změny, je to jen vzhled klienta. Postavička trávu rozhrne a ta se vrátí (`shots/28_trava_C_pruchod*.png`).
- **Komplikace:**
  - Na plném ostrově (24 bloků) je přes 200 tisíc instancí a celek trval softwarově 588 ms na snímek proti 145 ms. Proto přibyla úroveň detailu (viz skupina 7) a s ní je to 240 ms.
  - Detail louky trvá 154 ms místo 66 ms. Ortografická kamera kreslí i bloky za sebou v zákrytu.
  - Stavba vegetace bloku zabere 14–17 ms místo 0,3 ms, což se projeví při vkládání bloku a kopání.
  - Stopa v nízké trávě je slabá stejně jako ve studii.
  - Okno stopy 32 × 32 jede jen za první postavičkou, další postavičky mimo okno trávu nerozhrnou.
  - Herní postavička v prototypu zatím není, testovací je jen v `grass_demo.gd`.
- **Další krok:** stopa pro víc postaviček (víc oken nebo jedna textura na blok). Hustota podle vzdálenosti i v detailu. Stavbu trsů přesunout do vlákna nebo C# spolu se skálou.

### ✅ Dráha kroků a vítr sdílené pro všechnu vegetaci (2026-11-17 12:30)
- **Směr:** textura s časem šlápnutí; tráva se rozhrne, 0,35 s zůstane položená a za 1,6 s se vrátí; každý druh má jen vlastní parametry.
- **Zlepšení:** procesor zatíží jen 0,2–0,6 ms na snímek a výsledek je deterministický; stopy můžou dělat i vesničané, zvířata a vozy.
- **Rozhodnutí:** Jan souhlasí, stejný princip i pro další vegetaci.

## 6 Vzhled a textury

### ✅ Kawaii toon vzhled s obrysy (2026-11-17, noc)
- **Zlepšení:** jednotný pastelový styl terénu, objektů i vegetace.
- **Komplikace:** stěny při otočení kamery černaly kvůli `step()` v toon shaderu (opraveno, video natočeno znovu).

### 🧪 Textury materiálů z Gemini (2026-11-17, noc / 11:40)
- **Směr:** 512 px na materiál, opakování na 4 jednotky, tedy 128 px na buňku (při 0,5³ 64 px na stranu buňky).
- **Zlepšení:** zrnitost z blízka.
- **Komplikace:** z dálky skoro neviditelné; první sada měla rámečky a měď vypadala jako železo (předěláno na v2).

### ✅ Písek s procedurálním zrnem a přechodové pásy jako samostatný materiál, schváleno Janem 14:27 (2026-11-17 14:40 · `napojeni-studie/`, shots `30_napojeni_mekkost_*`)
- **Směr:** Jan (14:14): písek je moc sytý a bez textury, takže hranice louka–písek–voda se slévají. Změny: šedobéžový písek, procedurální zrno a čeřiny v shaderu, u vody pás uježděného mokrého písku (0,75 buňky, šedší, čeřiny podél břehu) a před loukou pás písku prorostlého trávou (1,1 buňky, zelené skvrny a řídké nízké trsy). Všechno se dá přepnout (`sand_look`, `sand_detail`, `bands`, `band_*`, `mix_tufts`).
- **Zlepšení:** břeh se čte jako čára voda | mokrý písek | suchý písek a louka už nesplývá s pláží. Nejlépe vychází v duální mřížce.
- **Komplikace:** je potřeba 4. vzdálenostní pole (asi +25 ms při stavbě) a snímek je o 3–7 ms pomalejší (softwarově). U klasické mřížky pásy kopírují zuby po buňkách.
- **Další krok:** Jan potvrdí vzhled, pak to přenést do terénního shaderu prototypu.

### ✅ Procedurální zem louky pod trsy C, varianta 3 „sladěná“ (zem i trsy ze stejného šumu), schváleno Janem 14:52 (2026-11-17 14:40 · `trava-studie/proc.tscn`, shots `32_trava_procedural_*`)
- **Směr:** Jan: „Když máme procedurální písek, co zkusit i procedurálně tu trávu?“ Trsy C zůstávají, procedurální je zem pod nimi: méně sytá zelená, velké fleky (světlejší/tmavší/žlutější), suchá místa, svěží skvrny s jetelem, žíhání stébel po větru, zrno 22 na buňku jako u písku, světlejší stopa. Varianty 0 plochá / 1 jemná / 2 výrazná / 3 sladěná (trsy převezmou tón louky ze stejného šumu, `ground_match`). Parametry `pg_*`.
- **Zlepšení:** louka už není jednolitá, fleky a suchá místa jsou vidět z herní kamery i přes trsy. Ve variantě 3 jsou na suchém místě suché i trsy, takže zem a tráva drží pohromadě. Doporučená varianta 3.
- **Komplikace:** softwarově +1–2 ms v celku, +5–7 ms při zemi přes celou obrazovku, sladění trsů dalších 1–4 ms (šum ve vertex shaderu). Varianta 2 je na celý ostrov moc kontrastní.
- **Další krok:** Jan vybere variantu, pak přenést `meadow_proc` do terénního shaderu prototypu (trávu i písek jednou sadou).

### ✅ Pec: sloty, recepty, poznámkový blok a minihra (2026-11-17 17:37–17:49, rozhodnutí Jana)
- **Směr:** pec je daná stavba se sloty pro materiál, palivo a příměsi a s nastavením teploty. Výsledek se počítá z vlastností materiálů, takže se dá experimentovat se slitinami. Kdo experimentovat nechce, recept najde nebo koupí a recept vyplní sloty. Data o tavení a slitinách se doplní z veřejných zdrojů (Wikipedie) do ZDROJE.md.
- **Poznámkový blok (17:37):** u pece je blok na recepty. Hráč si zapisuje, co a jak zkusil, a z poznámek si sestaví vlastní recept.
- **Minihra (17:39):** tavení v peci je zároveň minihra.
- **Ochrana receptů (17:49):** každý hráč má ideální bod (např. přesnou teplotu nebo čas přidání) posunutý jinam uvnitř povoleného rozsahu, odvozený ze seedu hráče. Recepty se tak nedají jednoduše opsat.

### 🧪 Skrytí podzemí na bocích a řezech bloku (2026-11-17 20:05 · `godot-prototyp/`, shots `40_skryti_*`)
- **Směr:** Jan (19:50, přes Willage-backend): při pohledu na blok jsou na bocích a řezech vidět vrstvy zeminy. Pod povrchem se boky a řezy kreslí jednou neutrální texturou (výchozí hlína, volitelně skála), skutečný materiál až když hráč buňku odkope a stěna sousedí se vzduchem spojeným s povrchem (obloha nebo jáma). Chybějící soused (mlha, okraj ostrova) buňku neodkryje. Řez (PageDown) materiál neodkryje. Data buněk zůstávají stejná, mění se jen vykreslování. Přepínače `hide_undiscovered`, `xray`, `undiscovered_look`, `col_undiscovered` a `undiscovered_darken` jsou v `SurfaceParams` (CLI `--surface.xray=1`, ladicí okno).
- **Zlepšení:** bok ostrova a řez už neukazují ložiska ani vrstvy kamenů; ve vykopané jámě je skutečný materiál vidět (`shots/40_skryti_{bok,rez,jama,xray}.png`). Výpočet odkrytí 0,2 ms. Stavba sítě 53 ms bez skrytí a 60 ms se skrytím, vložení bloku 449 / 424 ms, kopání uprostřed 172 / 138 ms a u hrany 316 / 267 ms (rozdíl je v šumu a v sousedech slotu, skrytí samo o sobě nezpomaluje).
- **Komplikace:** klient má v paměti celé pole, upravený klient by mohl vidět do země – teď se to neřeší. Přirozené srázy otevřené k obloze ukazují skutečný materiál té buňky. Od 20:14 (gen-v3 v prototypu) má prototyp jeskyně: neodkrytá se kreslí jako plná neutrální buňka, prokopaná se odkryje průchodem vzduchem od oblohy (výpočet odkrytí 0,2 → 0,55 ms).
- **Další krok:** Jan vybere texturu skryté stěny (hlína / skála) a sílu ztmavení s hloubkou.

### 🧪 2D tileset s duální mřížkou a rohovou rampou (2026-11-17 21:10 · `tileset2d-studie/`, shots `43_tileset2d_*`)
- **Směr:** Jan 20:42: ukázat malý vzorek buněk ve 2D přes tilesety, tři materiály, dvojitá mřížka; listy vygenerovat z assetů v knihovně. Materiály jsou tráva, písek a hlína. Přístup je vrstvená duální mřížka (16 rohových dlaždic na materiál, priorita hlína < písek < tráva) [1][4][10], ne 81 kombinací. Izometrie 2:1 s horní plochou a sukní, pastel podle Janova Gemini renderu [8] (pixely z něj použité, JPEG alfa vyčištěná) vedle texturované varianty z Gemini v2 [7]. Jan 21:05–21:07: rohová rampa ze skici [11] – buňka se rozdělí na podmřížku 4 × 4, hladiny 1–4 jako skládané vrstvy stejných 16 dlaždic (ne 4⁴ = 256). Počet hladin je parametr (`levels`). Tvar hladiny je `shaped` nebo `full` (`shape=`): varianta „všechny tvarované“ proti „1 a 3 plné desky, 2 a 4 rampa“.
- **Zlepšení:** přechody tří materiálů v duální mřížce, srovnání stylů, náznak výšek sukní. Rampa ukazuje sestup 4 → 1 v jedné buňce (schody po 0,125 m), mírnější svah přes 3 buňky, srovnání se schody po celých buňkách (0,5 m) a srovnání tvaru hladin.
- **Komplikace:** čtvrtinová hladina je jen vykreslení – data buňky zůstávají 1 × 1 × 0,5 m. Na ostrově 8 × 8 bloků by naivní 4 × 4 ve všech buňkách dala asi 1 milion zemních dlaždic; zjemňovat se mají jen svažité buňky. Plné liché hladiny neurazí počet vrstev, jen lomení okraje.
- **Další krok:** Jan vybere iso vs. pohled shora, velikost dlaždice, vodu / výšku, a která varianta tvaru hladin je čitelnější.


### 🧪 2D tileset gemini2 z nových Gemini assetů (2026-11-17 21:48 · `tileset2d-studie/`, shots `43_tileset2d_*_gemini2.png`)
- **Směr:** Jan 21:28: třetí vzhled `gemini2` z `gemini/tileset2d/` [12]. Horní plochy se stáhnou na velikost dlaždice a promítnou na kosočtverec; sukně je z `bok-hlina` po ořezu oblohy a vodorovném zacyklení. Snímky s gemini2 jako hlavním vzhledem a trojité srovnání pastel / textura / gemini2.
- **Zlepšení:** švy horních ploch i boku po offset-blendu klesly na max. rozdíl zhruba 2–7 (předtím desítky až 180). Obrys a ret trávy jen na hranici materiálu nebo výšky — souvislá hlína už není v mřížce. Rovné přední stěny a vnější stěny rampy berou pruh z bok-hlina; mezery ve stupních rampy jsou menší.
- **Komplikace:** tráva má periodu 256 px (na mapě každé 2 dlaždice) a opakování trsů je pořád vidět; na hlíně a písku méně. Na lomeném pobřeží sukně ještě zuby (spojovací stěna jen na úplné odhalené hraně, ať netrčí do prázdna). Na trávě zůstává slabší mřížka z navazování dlaždic.
- **Další krok:** Jan posoudí, jestli je opakování trávy a zuby na pobřeží přijatelné, nebo chce jiný zdroj / větší rozmanitost.


### 🧪 2D tileset s popisky místo textur (2026-11-18 12:59 · `tileset2d-studie/`, shots `43_tileset2d_*_text.png`)
- **Směr:** Jan 18. 11.: jeden set, kde materiály budou jen text na textuře. Nový vzhled `text` (`--style=text`, v play klávesa X): na každé ploše české jméno materiálu (tráva / písek / hlína) na neutrálním, odlišném podkladu. Stejné 16dílné rohové sady, priorita hlína < písek < tráva, sukně i rampa jako u ostatních vzhledů.
- **Zlepšení:** popisky jsou vodorovné v rastru dlaždice (ne zkosené v UV), na plné desce velké středové slovo a menší u vrcholů, ať i rohové kusy nesou jméno. Podmřížka 32 × 16 se kreslí nativně (4× zmenšení by písmo znečitelnilo). Snímky se stejnou sadou pohledů jako gemini2, přípona `_text`, srovnání pastel / gemini2 / text.
- **Komplikace:** na nejmenších jednorohových úlomcích se slovo někdy ořízne. Na vnějších stěnách rampy spojovací kvádry z `bok.png` často ukážou jen část slova „hlína“ (úzké UV okno). Sukně na lomeném pobřeží má pořád zuby. Snímek listů je vysoký pruh — čitelnější je `assets/tilesets/text/listy.png`.
- **Další krok:** Jan ověří, jestli jsou popisky na vzorku a ve styku dost čitelné.


### 🧪 Klasická izometrie a Janovy 4×4 dual-grid listy (2026-11-18 13:40 · `tileset2d-studie/`, shots `43_tileset2d_*_klasik.png`, `43_tileset2d_*_jan.png`)
- **Směr:** Jan po vysvětlení duální mřížky (proč popisky nejsou plné kostky): „Udělej klasickou isometrickou mřížku a klasický tilsety.“ Režim `--grid=classic` (klávesa C): 1 buňka = 1 plná kostka 128 × 64 + souvislá levá/pravá sukně, bez rohových přechodů, výšky jako skládané kvádry. Rampy zůstávají v duální mřížce. Nejdřív vzhled `text`, levně i pastel a gemini2. Jan pak poslal tři listy 4 × 4 × 64 px [13] a upřesnil, že jsou pro dual grid, ne pro klasiku. Vzhled `jan` je tedy jen v duální mřížce: bitmaska z rohů, bílá → průhledná, pohled shora nativně a iso 2:1 s sukní na zemi.
- **Zlepšení:** opravená pravá sukně (parametr stěny šel dřív od horního vrcholu místo od pravého, pravý bok chyběl). V classic režimu na sebe stěny navazují po hraně ostrova. Snímky `_klasik` (vzorek, spoj, výšky, listy, srovnání dual/classic u textu) a `_jan` (vzorek, spoj, listy, shora).
- **Komplikace:** na sukni vzhledu `text` v klasice je „hlína“ vodorovně přes obě stěny a někde se řeže. Duální pobřeží u pastelu/textu má pořád zuby na nepravidelné hraně (u `jan` jsou stěny z plných kosočtverců souvislejší). Rampy v classic nejsou. Snímek listů se v 1280 × 720 vejde jen jako náhled — čitelnější jsou `assets/tilesets/text-klasik/listy.png` a `assets/tilesets/jan/listy.png`.
- **Další krok:** Jan na telefonu ověří plné kostky v `_klasik` a jestli jeho listy v `_jan` / `_shora_jan` sedí v rozích.




## 7 Výkon

### 🧪 Úroveň detailu trávy podle přiblížení (2026-11-17 13:40 · `godot-prototyp/scripts/grass.gd`)
- **Směr:** trsy každého bloku jsou v bufferu MultiMesh po osminách (každý 8. trs každého sloupce). Při oddálení ortografické kamery se kreslí jen část (`visible_instance_count`, plná hustota do záběru 20 jednotek, minimum 1/8), kvítky vždy celé.
- **Zlepšení:** plný ostrov celkem 588 → 240 ms na snímek (softwarově), startovní ostrov 189 → 120 ms. Z dálky rozdíl vidět není, nic se nepřepočítává.
- **Komplikace:** v detailu nepomáhá, tam se kreslí vše včetně bloků v zákrytu.

### 🧪 Rychlá cesta pro rovnou louku a jednotné dlaždice (2026-11-17 15:30 · `godot-prototyp/scripts/surface/shore_fields.gd`, `grass.gd`)
- **Směr:** sloupec, kolem kterého je 3 × 3 rovné louky daleko od okraje, vezme výšku přímo ze schodu, bez vzorkování polí po trsech. Dlaždice se 4 stejnými rohy vrací váhy bez šumu (výsledek je stejný).
- **Zlepšení:** kopání 312 → 123 ms, vložení bloku 907 → 575 ms na blok, pole bloku 56 → 38 ms.
- **Komplikace:** žádná viditelná, platí jen pro vnitřek louky.

### 🧪 Horká smyčka v C# (2026-11-17 12:40 · `skala-studie/csharp_bench/`)
- **Zlepšení:** celý blok 65–120 ms, 1 chunk 2,8 ms, stejný výsledek jako GDScript.
- **Komplikace:** na boxu není Godot .NET, takže C# zatím neběží uvnitř hry.

---

## 8 NPC a dialogy

### 🧪 PROP simulace života ve vesnici (2026-12-04 18:40 · `docs/Resources/Simulace/PROP_SIMULACE_VESNICE.md`, větev `simulace-vesnice`)
- **Směr:** Jan t1245: vytvořit simulaci života ve vesnici. První prototyp jako headless C# knihovna bez Godotu: asi 20 vesničanů s potřebami a cílem, dobytek a predátoři. Navazuje na existující jádro tvora a katalog modulů; rozhodování z potřeb skórováním užitku, pevný tik 10–20 Hz, prostorová mřížka, interakce jako události, tenká paměť a vztahy.
- **Zlepšení:** zápis rozsahu, měření, rizik a kroků implementace (každý krok na vlastní větvi). Kód se zatím nepíše.
- **Komplikace:** v C# zatím není herní simulace entit (jen generování světa). Katalog bere paměť jako rozšíření; v prototypu je navržená tenká verze podle t1228. Několik rozhodnutí je otevřených (frekvence tiku, poměr času, hloubka střetu, jádro u hráče, podoba scény).
- **Další krok:** Jan schválí PROP a otevřené otázky; pak první implementační větev (hodiny a měření). Testy zatím neděláme (t1240).

### 🧪 Všímavost: vstupy a výstupy, ověření překrytím, ukazatel podezření (2026-12-04 19:58 · `docs/Resources/Spolecne/Vsimavost_PARAMETRY.md`, větev `simulace-vesnice`)
- **Směr:** Jan t1248 / t1249: stejné jádro všímavosti pro zvěř, NPC, lidi i hráče, parametry podle druhu. Každá bytost má výstupy (pach, zvuk, viditelnost) a vstupy (čich, sluch, zrak jako výseč). Ověření při protnutí odpovídajících rádiusů; korekce činností a větrem. Detekce přes ukazatel podezření (klid → podezření → zjištěno), ne hodem kostkou v tiku. Příklad zůstává vlk a laň.
- **Zlepšení:** zápis jako společný blok k modulu `vnimani`; odkazy z popisu tvora, katalogu, README a PROP. V PROP se vnímání posouvá ze „až později“ na schválený návrh; zapojení do prvního prototypu je otevřené.
- **Komplikace:** síla podnětu podle hloubky překrytí je označená jako návrh čekající na potvrzení. Čísla (rádiusy, úhly, procenta, prahy) nejsou schválená.
- **Další krok:** Jan potvrdí nebo upraví pravidlo o hloubce překrytí a řekne, zda všímavost patří už do prvního prototypu. Testy zatím neděláme (t1240).

### 🧪 Všímavost v prvním prototypu a seznamy reakcí (2026-12-04 20:08 · `docs/Resources/Spolecne/Vsimavost_PARAMETRY.md`, větev `simulace-vesnice`)
- **Směr:** Jan t1250: všímavost patří už do prvního prototypu. Každá entita má whitelist a blacklist: na whitelistu klid a pohoda, na blacklistu ohrožení, u nezařazeného obezřetnost. Srny se navzájem neplaší, vesničané se ve vesnici neberou jako hrozba; vyhýbání konkrétní osobě spustí strach, vyhýbání a obezřetnost.
- **Zlepšení:** otázka 7 v PROP uzavřená; rozsah prototypu a krok `sim-vsimavost` upravené. Seznamy zapsané u všímavosti, s odkazem z paměti.
- **Komplikace:** jako návrh k potvrzení zůstává síla podnětu podle hloubky překrytí a tři body k seznamům (vnímání běží u všech, dvě vrstvy, posun jedince pamětí a vztahy).
- **Další krok:** Jan potvrdí nebo upraví návrhy u seznamů a zbývající otevřené otázky PROP. Testy zatím neděláme (t1240).

### 🧪 Seznam zájmu (cíle) u všímavosti (2026-12-04 20:15 · `docs/Resources/Spolecne/Vsimavost_PARAMETRY.md`, větev `simulace-vesnice`)
- **Směr:** Jan t1251 / t1252: třetí seznam je seznam zájmu (cíle), zapíná se podle potřeb. Hladový vlk má aktivní kořist a loví, najedený ji bere jako nezařazeného; whitelist vlka tvoří družka a smečka. Cíle mají priority (laň, prodejce, manželka): primárně lov, cestou lze zastavit a vyřídit potkaný cíl, nebo se priority přehodnotí. Whitelist a blacklist jsou stabilní, mění se hlavně aktivní zájem.
- **Zlepšení:** zápis u seznamů ve všímavosti, odkaz v PROP.
- **Komplikace:** jako návrh k potvrzení zůstává výpočet priority (síla potřeby, hodnota cíle, vzdálenost), pravidlo příležitosti cestou a paměť rozdělaného hlavního cíle. Časový limit „krátké věci“ je otevřený.
- **Další krok:** Jan potvrdí nebo upraví návrhy k prioritám a příležitosti. Testy zatím neděláme (t1240).

### 🧪 Rozsah prototypu po odpovědích t1253 (2026-12-04 20:26 · `docs/Resources/Simulace/PROP_SIMULACE_VESNICE.md`, větev `simulace-vesnice`)
- **Směr:** Jan t1253 uzavřel otázky 2, 4, 5 a 6. Herní den poběží zrychleně, poměr půjde nastavit. Hráčova postava má stejné principy vnímání, ale rozhoduje se sama, takže rozhodovací část se u ní nepoužije; dostává stejné informace, i jen vizuálně, a entita, kterou herně nevnímá, se mu nezobrazí. Scéna poběží na našem terénu: prototyp čte výstup `Willage.Gen` přes tenké rozhraní nebo adaptér, ne přímou závislostí. Druhy v prototypu jsou laň (jelen evropský), zajíc polní, vlk a 2–3 NPC; dobytek, kur a stádo sem nepatří. Zajíc má nový stručný profil. Otázky 1 (10, nebo 20 Hz) a 3 (střet / lov) zůstávají otevřené; zapsané doporučení čeká na potvrzení: 10 Hz s možností nastavení a zjednodušený lov (plížení, honička, ulovení, nebo útěk) bez plného boje.
- **Zlepšení:** aktualizovaný rozsah, rizika a kroky implementace v PROP (včetně kroku `sim-teren`); odkaz z všímavosti; typové zařazení zajíce polního.
- **Komplikace:** otevřené zůstávají frekvence tiku a hloubka lovu. Přímá vazba na typy generátoru je riziko, proto jen adaptér.
- **Další krok:** Jan potvrdí nebo upraví doporučení k otázkám 1 a 3 a zbývající návrhy u všímavosti. Testy zatím neděláme (t1240).

### 🧪 Nebezpečnost skupiny u stádovosti (2026-12-04 20:29 · `docs/Resources/Zivocichove/_PARAMETRY.md`, větev `simulace-vesnice`)
- **Směr:** Jan t1254: stádo nebo smečka se v určitých případech chová jako jedna entita se svou nebezpečností. Predátor podle ní zvažuje, jestli je skupina bezpečná kořist, nebo už riziko, které ho odradí. Patří to jako parametr ke stádovosti: u vlků a dravců ve smečce nebezpečnost výrazně roste, u ovcí se skoro nemění.
- **Zlepšení:** zápis u živočichů, poznámka u vlka a ovce, odkazy z všímavosti (seznam zájmu), z modulů, z živé bytosti a z PROP. V PROP je to pozdější rozšíření mimo první scénu (ta má jen jednu laň).
- **Komplikace:** jako návrh k potvrzení zůstává vzorec (součet nebezpečnosti členů krát koeficient skupiny podle druhu), porovnání se silou predátora a ochota riskovat s hladem napojená na priority seznamu zájmu, a sdílený poplach ve skupině.
- **Další krok:** Jan potvrdí nebo upraví návrhy ke vzorci, hladu a poplachu. Testy zatím neděláme (t1240).

### 🧪 Vznik a zánik skupiny u stádovosti (2026-12-04 20:33 · `docs/Resources/Zivocichove/_PARAMETRY.md`, větev `simulace-vesnice`)
- **Směr:** Jan t1255: skupina (stádo, smečka) je jen dočasný stav podle rádiusu, v němž se kusy pohybují. Když se příliš vzdálí nebo rozutečou, skupina se ruší. Stádovost dočasně upravuje parametry entit; bonus člena závisí na tom, kolik dalších členů má ve svém rádiusu (vlk uprostřed smečky má největší bonusy, nejvzdálenější třeba jen od jednoho souseda). Nebezpečnost skupiny z t1254 z toho vychází z lokálních bonusů členů.
- **Zlepšení:** doplněný rozpis vzniku a zániku u živočichů; krátká zmínka v PROP u pozdějšího rozšíření a odkaz z všímavosti.
- **Komplikace:** jako návrh k potvrzení zůstává propojení přes vzájemný whitelist a rádius soudržnosti (souvislá komponenta), dva rádiusy proti blikání a možnost rozdělení, přepočet zhruba jednou za vteřinu přes mřížku, typ bonusů (odvaha, vnímání, útok nebo obrana) a dřívější návrhy k výpočtu nebezpečnosti, hladu a sdílenému poplachu.
- **Další krok:** Jan potvrdí nebo upraví návrhy ke vzniku skupiny, rádiusům a přepočtu. Testy zatím neděláme (t1240).

### 🧪 PROP připravený ke schválení: potvrzené návrhy, 10 Hz, lov a skupinka laní (2026-12-04 20:40 · `docs/Resources/Simulace/PROP_SIMULACE_VESNICE.md`, větev `simulace-vesnice`)
- **Směr:** Jan t1256 potvrdil dosavadní návrhy u všímavosti a stádovosti (síla podnětu podle hloubky překrytí, dvě vrstvy seznamů a posun jedinců pamětí, vnímání u všech, priorita cíle a příležitost cestou, výpočet nebezpečnosti skupiny, hlad, sdílený poplach, řetězové propojení, dva rádiusy a přepočet zhruba jednou za vteřinu). Délka „krátké věci“ zůstává parametrem bez čísla. Potvrdil také pět bodů obecného chování zvěře (potřeby, stavy chování, parametry druhu, archetypy, vztah k lidem). Otázka 1: tik 10 Hz s možností nastavení. Otázka 3 / t1257: zjednodušený lov (plížení, honička, ulovení, nebo útěk); když predátor kořist dostihne, vyhodnotí se jen smrt, nebo útěk živá — podrobný boj až později. První scéna má skupinku 3–4 laní, takže stádovost patří do prototypu.
- **Zlepšení:** značky „návrh, čeká na potvrzení“ u těchto bodů přepsané na schválené; obecný rámec zvěře zapsaný u živočichů; v PROP uzavřené otázky, upravený rozsah, kritéria, rizika a krok `sim-stadovost`. PROP je připravený ke schválení před kódem.
- **Komplikace:** čísla (rádiusy, koeficienty, prahy, délka krátké věci) se doplní až při implementaci. U živočichů zůstávají starší otevřené otázky (skupina Role, taxon postavy, dovednost chovu, slovní vs. číselné stupnice, forma prasete, hloubka potřeb podle druhu, výkon velkých stád). U všímavosti je otevřené, zda vítr stačí jako jednoduchý stav prostředí.
- **Další krok:** Jan schválí PROP, pak první implementační větev `sim-hodiny`. Testy zatím neděláme (t1240).

### 🧪 Plán implementace programového jádra simulace (2026-12-04 20:58 · `docs/Resources/Simulace/PLAN_IMPLEMENTACE_JADRA.md`, větev `sim-plan`)
- **Směr:** Jan t1258 schválil PROP. Willage-backend slučuje `simulace-vesnice` (`cb3c4a6`) do main; ta větev se dál nemění. Na větvi `sim-plan` je návrh jádra s moduly: projekty `Willage.Sim` / `Willage.Sim.Testy` / adaptér `Willage.Sim.Gen`, komponenty a systémy bez ECS frameworku, první vlna modulů, JSON profily druhů jako návrh a pořadí větví `sim-hodiny` až `sim-stadovost` s konzolovými testy ve stylu `Willage.Gen.Testy`.
- **Zlepšení:** plán navazuje na existující `cs/` (net9.0, bez Godotu, fasáda a adaptéry, běžec `T`). Godot až později přes fasádu. Měření času tiku od prvního kroku.
- **Komplikace:** k rozhodnutí s Janem zůstává formát profilů, samostatný projekt adaptéru, výchozí poměr zrychlení dne, velikost buňky mřížky a zda headless scéna hned obsahuje hráčovu postavu.
- **Další krok:** Jan potvrdí nebo upraví plán a otevřené otázky; pak větev `sim-hodiny`. Actions ani produkční kód v tomto kroku nejsou.

### 🧪 Plán jádra: odpovědi Jana a zjištění v GEO (2026-12-05 01:42 · `docs/Resources/Simulace/PLAN_IMPLEMENTACE_JADRA.md`, větev `sim-plan`)
- **Směr:** Jan t1260u: profily druhů v JSON; samostatný projekt `Willage.Sim.Gen`; do prototypu jednoduchý jednodruhový terén; herní den 24 minut (1 reálná minuta = 1 herní hodina, poměr 60, nastavitelný); velikost buňky mřížky vycházet z GEO; hráč jen rozhraní, filtr viditelnosti později s Godotem. GEO: buňka 0,25 m, segment 8 m (32 buněk), blok a sloupec 128 m, hrubé mapy 32 m; terén nabízí `IGeologie` (jádro) a `IDotazySveta.Bod` (fasáda, Q16).
- **Zlepšení:** plán obsahuje sekci Rozhodnutí a zjištění v GEO; mřížka 8 m = segment (násobky nastavitelné), `ITerenniPovrch` jako úzké vlastní rozhraní tvarem blízké `BodDto`, adaptér nad `IDotazySveta.Bod`.
- **Komplikace:** dvě odvozené volby (obalit GEO rozhraní místo přímého použití; výchozí buňka 8 m) jsou označené „návrh, čeká na potvrzení“.
- **Další krok:** větev `sim-hodiny`. Testy jádra zatím nespuštěny.







---

# B. Zamítnuté směry

## 1 Prototyp a buildy
- **Jeden Windows zip jako příloha:** přes 25 MB, nahrazeno 7z ve dvou částech.
- **Editor staveb s pohyblivými díly (vodní kolo, hřídele, převody), 2026-11-17 17:40:** Jan: příliš složitá mechanika, zamítnuto. Stavby budou předem dané.

## 2 Terén a tvar
- **Hybrid s kvádry, posun izočáry a plošina se zkosením pro samostatné buňky (napojeni-studie, 14:41, zamítnuto Janem 14:55):** zůstává současná duální mřížka (`dual_shape=0`); samostatné buňky se slijí do flíčků a břehy jsou svahy. Varianty zůstávají ve studii jako volba.
- **Hory jako jednoduché kopečky (původní generátor):** Jan: příliš pravidelné.
- **Relief v2.1: nepravidelné eliptické vrcholy:** byl to krok správným směrem („mnohem lepší“), nahradily ho terasy v2.2. Zůstává dostupný přes `relief_version`.
- **Klasická mřížka pro povrch louky, písku a vody (napojeni-studie, přístup 1, 13:30, zamítnuto Janem 14:04 pro povrch):** přechod se řeší na hranách buněk. Silnější materiál přesahuje pásem do sousední buňky, princip Wang / blob dlaždic [8][10]. Je levná a čitelná, jenže břeh je zubatý a louka končí u vody útesem. Pro útesy a skálu zůstává.
- **Posun izočáry jako řešení samostatných buněk (napojeni-studie, 14:41):** osamělá buňka je větší, ale pořád plochá a bez výšky. Rovné hrany louky se posunou do písku. Nahrazeno hybridem.
- **Plošina + zkosení jako výchozí tvar duální mřížky (14:41):** drží výšku, ale celý terén je zase hranatý jako mřížka. Síť má 2,2× víc trojúhelníků. Zůstává jako `dual_shape=2` pro případ, že Jan chce méně oblé přechody všude.
- **Louka u vody bez úprav břehu (14:41):** světlý proužek dna a plná pěna vypadají jako pláž. Nahrazeno travnatým břehem s bahnem a slabší pěnou.
- **gen-v3 v1: hlína jako zbytek pod povrchem (18:59, nahrazeno variantou 2 Jan 19:18):** zbytek hlíny zůstal jako tečky v kameni (0–6 %) a vrstvy nečisté (0,80–0,86).
- **gen-v3: fáze B „rudy do kamene“ (18:46, zrušeno Janem 18:56):** nahrazeno rudami jako položkami, později parametrem `host` (c).
- **gen-v3: kámen odspodu přes BFS hromady (19:30):** pořadí kamenů odspodu s BFS vrstvami dalo čistotu 0,778 proti 0,814 výchozího pořadí a 75–104 ms; nahrazeno tvarem stratum (0,946, 22 ms).
- **Pěna z hloubkového bufferu (rešerše):** u izometrické kamery a malých vod dává nerovnoměrný pás [14][15]. Nahrazeno vzdálenostním polem.

### ❌ Hladina jako čistě tlumená kopie reliéfu (β = 0) (2026-11-26 8:31 · krok 4, `shots/krok04/beh1_beta0.json`)
- Na mírném startovním světě (povrch 67–94 m) hladina nikde nedosáhla povrchu: 0 % vývěru, 0 pramenů. Nahrazeno zesílením údolí β = 1.

## 3 Rozlišení bloku
- **16 × 16 × 64 s buňkou 1 × 1 × 0,5 jako cílový vzhled:** Jan: „moc hrubé“. Zatím zůstává ve hře, jemnější rozlišení je ve zkoušce.

## 4 Skála
- **A: kostky s texturou:** kámen, balvan i skála vypadají stejně, vypadá to jako otexturované kostičky.
- **B: rozbité kostky (zkosení, šum, praskliny):** levné (asi 3× dražší než A) a mřížka zůstává čitelná, jenže shluk působí poskládaný z kostek. Zůstává jako levná záloha.
- **D: hybrid s kameny z Blenderu:** kámen shluku se roztáhne na jeho obdélník, takže se ztratí tvary L a T; výkon jako C. Dával by smysl jen pro ručně dělané kameny jako objekty.
- **C přes celou mřížku (bez omezení na povrch):** 7 s na blok, nahrazeno verzí jen u povrchu.
- **Mikrooptimalizace GDScriptu:** přinesly jen asi 10 %, cesta vede přes C# nebo GDExtension.
- **Chunky 16³ pro kopání:** 167 ms na úpravu oproti 29 ms u 8³.

## 5 Tráva a vegetace
- **C ve výškách 0,15 / 0,05 (12:55):** trsy byly drobné a řídké a z pohledu kamery působily zase jako mech (`trava-studie/shots/27_trava_trsy_C_vysky_0.15_0.05.png`). Nahrazeno výškami 0,30 / 0,12 a vyšší hustotou.
- **Louka z původních trsů veg-v2 (jeden velký trs na 45 % sloupců):** v prototypu nahrazeno trávou C (13:40). Zůstává jen jako přepínač `--grass.enabled=0` pro srovnání.
- **Stopa přes celý ostrov jednou texturou:** pro ostrov 128 × 128 jednotek by to bylo kolem 9 MB nahrávání za snímek. Nahrazeno oknem 32 × 32, které jede za postavičkou.
- **B: jednotlivá stébla jako základ:** nejpřirozenější rozhrnutí ve vysoké trávě, jenže nízká tráva je řídká, stopa slabá a na celý blok by bylo asi 180 tisíc instancí. Zůstává nanejvýš jako ozdoba vysoké trávy u postavy. Jan 13:05 vybral pro louky variantu C (trsy s kytičkami), takže B definitivně vyřazena.

## 6 Vzhled a textury
- **Sytý plochý písek bez detailu (napojeni-studie, 14:14):** Jan: hranice louka–písek–voda se slévají. Nahrazen šedobéžovým pískem s detailem a přechodovými pásy.
- **Textura písku z Gemini jako jediný detail písku (14:40):** zblízka hezká (čeřiny, mušličky), z izometrické kamery skoro zmizí. Procedurální zrno a čeřiny jsou čitelnější. Gemini zůstává jako volba `sand_detail=1`.
- **Měkká hranice materiálu (soft 0,20–0,25):** rozmaže toon obrys a hranice se zase slévá. Ponechána ostrá nebo výchozí (0,05).
- **Gemini v1: jeden list se všemi texturami:** dlaždice měly rámečky a měď vypadala jako železo; nahrazeno samostatnými texturami v2.
- **Toon shader s ostrým `step()` řezem:** černé stěny při otáčení kamery, odstraněno.
- **Dlouhé žíhání stébel na procedurální louce (14:40):** čárky přes ~0,3 buňky po směru větru vypadaly z izometrické kamery jako déšť. Zkráceno na ~0,15 buňky a slabší.

## 7 Výkon
- **E64 V: svislá komprese pásem podzemí (2026-11-19):** jen 1,45 % pásem tělesa jsou články svislých řetězců bez bočních
  sousedů. Plný sestup ušetří 85 výběrů z 207 410 a čas se nezlepší. Odhad Gemini (10⁵ → 10⁴) na našich datech neplatí.
- **E64 prořezání podstromu při opravě I:** ponechat potomka s jinou bezpečnou oporou. Kmenový výkop zmenší jen
  47 393 → 44 822 pásem, protože hodnoty se tam opravdu mění. Kód nechávám (je dokázaně správný), přínos je malý.

## 8 NPC a dialogy

---

# C. Návrhy optimalizací

Nevyzkoušené nápady na zrychlení. Stav: 💡 návrh · 🔬 ověřuje se · po vyzkoušení se přesune do A (použito) nebo B (zamítnuto) s naměřeným výsledkem.

## 1 Prototyp a buildy
- 💡 **Godot .NET (C#) nebo GDExtension:** horké smyčky (stavba skály, trávy, sítí) přepsat z GDScriptu. Benchmark skály ukázal asi 10× zrychlení (983 ms na 65–120 ms na blok). Komplikace: na boxu zatím chybí Godot .NET.
- 💡 **Stavba bloků ve vlákně na pozadí:** síť, skála i tráva se staví mimo hlavní smyčku, aby položení bloku nebo kopání nezaseklo obraz.

## 2 Terén a tvar
- 💡 **Materiálová mapa duální mřížky v shaderu:** místo GDScriptu (teď 470–490 ms na 4 vzorky) počítat míchání ze 4 rohů přímo na grafice.
- 💡 **Nižší podrozdělení duální mřížky:** `--dual_sub=2` stáhne síť ze 244 ms a 13 440 trojúhelníků na 68 ms a 3 520 trojúhelníků. Ověřit, jestli je to vizuálně dost.
- 💡 **Hybrid a plošina: méně dělení na plochých místech:** síť má nerovnoměrné čáry kolem každé hrany (29 840 trojúhelníků). Na rovině by stačily 2 trojúhelníky na dlaždici, odhadem 2–3× méně.
- 💡 **Hybrid: hledání malých prvků a výšky podkladu v C# nebo předpočítat při změně buněk:** splat hybridu teď 1,2 s na 4 vzorky v GDScriptu. Výsledek (`pair_bevel` na hranu) cachovat po hranách.
- 💡 **Vzdálenostní pole k vodě jen pro okrajové bloky:** pole stojí asi 105 ms, bloky bez vody ho nepotřebují.
- 💡 **Při vložení bloku přestavět u sousedů jen pruh u hranice (prototyp, 15:30):** teď se sousedům přepočítá celé okno polí, síť i tráva (575 ms na blok). Stačí pruh široký 5 sloupců a jen trsy v něm.
- 💡 **Vzdálenostní pole na grafice nebo v C#:** chamfer 4 polí po 96 × 96 texelech stojí v GDScriptu kolem 38 ms na blok. Jump flooding v shaderu, nebo C# ve vlákně.
- 💡 **Kostkový mesher bez dělení ploch na čtvrtiny:** kvůli duální masce se horní plochy dělí na čtvrtiny a boky na poloviny. Dělit jen buňky na rozhraní duální oblasti.

- 💡 **Voda: skutečný tlak jen pro uzavřené nádrže (16:05, `voda-studie/`):** spojené nádoby a artéské prameny řešit hledáním hladiny souvislého tělesa vody (flood fill při změně), ne po buňkách každý tik [2].
- 💡 **Voda: „virtual pipes“ pro povrchové potoky:** tok mezi sloupci se setrvačností dá hladší potoky na výškové mapě [15]; buňkový model nechat jen pro vodu v zemi a dutiny.
- 💡 **Ložiska: seznam hostitelských buněk místo skenu (18:33, `lozika-studie/`):** semínka v L1/L3 hledají hostitele skenem celého objemu (až 16 384 buněk na semínko). Předpočítat jednou seznam buněk podle materiálu a vybírat z něj, při obřích cílech odhadem 2–3× rychlejší (teď 34 ms na blok).
- 💡 **Ložiska: jedno pole značek s čítačem místo nového pole na každé semínko:** šíření alokuje 16 KB na semínko; pole s číslem běhu ušetří alokace (při 50 semíncích na rudu znatelné).
- 💡 **Ložiska: dorůstání (L2/L4) jen z okraje tělesa:** teď BFS startuje ze všech buněk rudy, stačí okrajové buňky z předchozího běhu.
- (vrstvy kamene po sloupcích, vsakování jen v propustné oblasti a kontrola v jednom průchodu vyzkoušeny 19:19, přesunuto do A, gen-v3 (e))
- 💡 **gen-v3: L4 a `_fill_holes` / `_swap_specks` po sloupcích (20:05):** zbytek rozmístění (L4 dosazení, díry, tečky) stojí většinu z 17–29 ms; jedna fronta pro všechny vrstvové položky by ušetřila opakované skeny.
- 💡 **gen-v3: kapacita vody na serveru přesně jako klient (20:05):** místo odhadu přidělení se 0,4 spočítat oblast vsakování ze tvaru (4–9 ms v GDScriptu, v C# méně); pak nulový odtok bez rezervy.
- (validátor jen v testech: Jan 20:39 rozhodl, že validátor poběží vždy – viz A/2; zbývá souhrn brát hotový ze serveru místo zástupce, 2,1 ms)
- 💡 **Tok vody po kopání v C# nebo ve vlákně (21:05, `water_flow.gd`):** simulace stojí 0,6 ms/tik na 1 620 buněk v GDScriptu; v C# odhadem 10×, pak by šel celý tok v jednom snímku.
- 💡 **Tok vody: menší výřez v nasyceném písku:** BFS přes pohyblivou vodu bere celý nasycený pás (až 5 040 buněk); stačí buňky, jejichž hladina je nad vykopanou buňkou.
- 💡 **Tok vody: kontrola ustálení levněji:** 30 tiků ověření stojí ~18 ms na konci toku; ve hře ji pouštět jen v ladění a ponechat zachování součtu.
- 💡 **gen-v3 v C# ve vlákně:** generátor je čistá funkce (bajty zásobníku → bajty bloku), dá se pustit mimo hlavní smyčku a bez úprav otestovat proti `gen_v3_vectors.json`.
- 💡 **Ložiska v C# nebo ve vlákně:** běžný blok stojí 1,4 ms, jen zátěžové cíle (34–74 ms) by zasekly snímek; spouštět mimo hlavní smyčku spolu s generátorem.

- 💡 **Blueprint: jedno skalární pole na sérii místo Laplace na každou vrstvu (17:06, `blueprint-studie/RESERSE.md`):** vědecké implicitní modely (GemPy, LoopStructural) počítají souhlasné vrstvy jako izoplochy jednoho pole, mocnost ≥ 0, vyklínění v nule [18][21][23]. Ušetří opakované SOR (ve v2 až 17×, nejpomalejší blok 386 ms) a vrstvy se nemůžou křížit; tvar zůstane stejný v jemnějším rozlišení.
- 💡 **Blueprint: relace onlap / erode mezi sériemi (17:06):** GeoModeller/GemPy mají vedle vyklínění i vztah sérií: *erode* řeže starší vrstvy (vyzdvižená hora, sopouch, komín, dóm), *onlap* se o ně zastaví (sedimenty na úpatí, výplň pánve) [17][20]. Formalizuje Janovy typy hor a těles bez nového řešiče.
- 💡 **Blueprint: vrása jako deformace souřadnic pole (17:06):** antiklinála podle Laurenta a LoopStructural (fold frame, zakřivení slábne s hloubkou), ne jako samostatná výška každé vrstvy [21][24].
- 💡 **Blueprint: podmnožina hornin podle provincie nebo vesnice (17:06):** Vintage Story a Dwarf Fortress volí sady a mocnosti podle provincie/biotopu, ne po dlaždici [37][38][39]. Švy mezi bloky zůstanou čitelnější (otevřená otázka v2 č. 1).
- 💡 **Blueprint: tělesa jako implicitní primitiva / SDF (17:06):** sopouch, kimberlit, solný dóm a žíla jako 3D primitiva s relací *erode* (Paris 2019, *Arches*) [34][44]; stejný tvar v jemnějším rozlišení, na každou vrstvu plné 3D pole netřeba.
- 💡 **Blueprint: rezervoár a jeskyně jako vložený materiál + místní hladina (17:06):** vzduch/voda v zásobníku sloupce pod nepropustným stropem (*Arches*) a lokální hladina se bariérou jako Minecraft aquifer 1.18 [34][36]. Přesné objemy z receptu zůstanou.
- 💡 **Blueprint: stream-power eroze a kompetence až se povolí fyzika (17:06):** Cordonnier 2016/2018 — \(\partial h/\partial t = u - k A^m S^n\), \(k\) podle pevnosti vrstvy [31][32]. Teď nepočítat (Jan 16:5x); vzorec je připravený. Plné Badlands/Landlab/GOLEM při uložení bloku přeskočit.

### 💡 ~~Port geologie kroků 1–3 do C# kvůli mostu (2026-11-26 · krok 4)~~ → hotovo v kroku 5 (2026-11-26 9:27)
- Krok 4 tráví 99,6 % času čtením sloupců z GDScriptu (`vypln_sloupec` 7,3 ms na sloupec); C# část je ~0,1 s na blok. Port `svet_fn` + `geo_vrstvy` (rozhraní `IGeologie` už existuje) by blok s profily zrychlil z ~30 s řádově na desetiny sekundy. Podle Jana [pt906u] až když bude potřeba.

## 3 Rozlišení bloku
- 💡 **Jemnější rozlišení jen u povrchu:** 32 × 32 stojí asi 4× generování a 3× síť. Hloubku nechat hrubou a jemné buňky držet jen v horních vrstvách.

## 4 Skála
- 💡 **Skála přes Surface Nets v C# a ve vlákně:** spojit s přepočtem chunků 8³ při kopání (teď 29 ms na zásah).
- 💡 **LOD skály podle vzdálenosti:** zjednodušená verze má 4× méně trojúhelníků, zapojit ji automaticky podle vzdálenosti kamery.

## 5 Tráva a vegetace
- 💡 **Stavba trsů v C# nebo ve vlákně:** teď 14–17 ms na blok, projeví se při kladení a kopání.
- 💡 **Ořez bloků schovaných za jinými (occlusion culling):** v přiblížení se kreslí i bloky zakryté jinými, takže řídnutí podle zoomu tam nepomáhá (detail louky 154 ms místo 66 ms).
- 💡 **Řídnutí trávy i podle vzdálenosti od středu obrazu**, nejen podle zoomu.
- 💡 **Stopa pro víc postaviček:** jedna stopová textura na blok místo jednoho okna 32 × 32 kolem první postavičky.
- 💡 **Tráva u břehu: pole předvzorkovat na mřížku sloupce (15:30):** trsy u vody a písku teď vzorkují výšku, váhy a pole po jednom (vegetace bloku 49 ms místo asi 16 ms). Stačí mřížka 4 × 4 na sloupec a z ní interpolovat.

## 6 Vzhled a textury
- 💡 **Texturový atlas nebo pole textur** pro materiály, aby šel celý blok jedním draw callem.
- 💡 **Procedurální louka: velké pole předpočítat:** fleky, sucho a jetel (fBm, 3 × 3 oktávy) uložit do malé textury na blok (např. 32 × 32 px) a tón trsů zapéct do barvy instance při stavbě MultiMesh. Ve snímku zůstane jen drobné žíhání a zrno, sladění trsů pak nestojí nic.

## 7 Výkon
- 💡 **Měření na skutečné grafice:** všechna čísla jsou zatím ze softwarového vykreslování (llvmpipe). Udělat build a změřit na Janově GPU.
- 💡 **Profilovací přepínač v buildu:** výpis času na snímek a počtu instancí, ať se dá měřit přímo u Jana.
  Částečně splněno ladicím oknem (`--dev`, FPS, ms, instance), to ale do release exportu nejde. Pro měření u Jana udělat build s doplňkem.
- 💡 **Voda jen v aktivních buňkách a uspávání chunků (16:05, `voda-studie/`):** teď se každý tik projdou všechny buňky (blok 16 × 16 × 64 = 4,6–4,8 ms/tik v GDScriptu). Seznam buněk s vodou a „ustálené“ chunky 8³ přeskakovat jako Noita [13][14]; odhad < 1 ms na blok.
- 💡 **Voda: kontrolu bilance jen v ladění:** dva součty všech buněk za tik stojí ~0,37 ms z 4,7 ms (8 %); na serveru počítat bilanci jen z přítoků a odtoků.
- 💡 **Voda v C# / na serveru v celých číslech:** fixed-point objem (např. setiny buňky v uint16) = shodný výsledek klient/server a menší paměť; C# podle skály ~10× rychlejší.
- 💡 **E64 R: vážený rozpočet:** operace floodu je ~5× dražší než operace sestupu (F._nbrs a _outs alokují pole). Vážit ji v rozpočtu nebo flood přepsat na packed pole jako E. Na s32 je krok 33 ms i při 2k.
- 💡 **E64 R: okamžitá část:** hned po výkopu přepočítat jen výstupy na povrch (prameny, odtok, čas plnění) v okolí výkopu, hluboký sestup až v dalších krocích.
- 💡 **E64 režie kroku 0:** ug58.edit (delta uzlů B, pravidla D) stojí 10–25 ms na výkop i bez přepočtu. Dá se dělat jen nad stavem K (vb, X).
- 💡 **E64 paměť stavu K:** 33 B na pásmo a volání (40 MB na s64). Pole fch / nsib / psib jde nahradit jedním CSR dětí přestavěným jen v S, nebo držet stav jen pro volání v režimu preliv.
- 💡 **Voda: nižší frekvence tiků pro vzdálené bloky:** bloky bez hráčů počítat třeba 1× za 4 tiky s větším krokem.
- 💡 **GEO2 U1: bez alokací v `VrstvySloupce.Zastupci` / `Hranice` (2026-11-28, Jan t1051u: odloženo na později · `docs/sjednoceni/reporty/geo2-profil-prop.md`, větev `geo2-profil`):** bitově stejné. Pro každé pásmo jsou `band`, `posl` i pořadí klíčů konstantní — spočítat jednou v konstruktoru; `vahy` jako pole; vynechat `Keys.ToList()`, LINQ a `Podily()` alokující pole na každé volání. `Zastupci` je 60–73 % času v profilu (z toho 55–66 % alokace); jedno volání `Hranice` ~32 µs a 21 kB. Odhad −25 až −45 % času výchozí GEO2 (absolutně), GEO1 podobně −20 až −35 %. Poměr GEO2/GEO1 se změní málo (obě cesty zrychlí; na hornatině odhad ×2,8 → ×2,5). Pracnost 2–4 h, nízké riziko; mění sdílený soubor GEO1 (`VrstvySloupce.cs`).
- 💡 **GEO2 U2: větší paměť sloupců `ZasobnikVrstvySloupce.N` 4 → 32 (2026-11-28, Jan t1051u: odloženo na později · `geo2-profil-prop.md`):** bitově stejné (součet otisků stejný ve zkoušce, ta byla vrácena, necommitnuta). Změřeno: blok (3904, 1344) sloupce 8,15–8,47 → 7,05–7,15 s (−14 %); (1664, 1728) v šumu (−3 až −8 %). Zisk jen tam, kde kontaktní pásmo volá `Hranice` i v q′ (K4: 3,4 volání na sloupec proti 1,0 u GEO1). Pracnost 5 min; paměť +28 sloupců na vlákno.
- 💡 **GEO2 U3: `Hranice` sloupce q′ bez přesného povrchu (2026-11-28, **nedoporučeno** · `geo2-profil-prop.md`):** stejný princip jako zkrat v `geo2-kontakt-rychle` (`z` pod dolní mezí povrchu). Odhad ~5–8 % času GEO2, pracnost 3–5 h, střední riziko u povrchu. Jan t1051u U1/U2 odložil; U3 se nebere.
- 💡 **GEO2 U4: limit ×1,5 na blocích se šikmým kontaktem (2026-11-28, Jan t1079u: zatím nechat, místo k optimalizaci · `docs/sjednoceni/reporty/geo2-pomer-prop.md`, větev `geo2-pomer`):** po zrychlení `geo2-pomaly-blok` a `geo2-zbytek` drží ×1,5 na 29 z 33 standardních bloků (medián ×0,67), ale na blocích vybraných podle změřeného kontaktu je nad limitem 9 z 15 (×1,4–2,6), sopka seed 7 (2048, 1920) ~×4; standardní nad limitem seed 7 (2048,1024) ×1,74–1,97, (1856,1024) ×1,55–1,82, (1664,1728) ×1,54–2,02, seed 49 (1664,1728) ×1,63–1,66 (kontakt jen 4 %, příčina neznámá). Příčina: na šikmém kontaktu padá q′ do sousedního sloupce, každé `Pred(q′)` potřebuje nové `GeoVrstvy.Hranice` (~500 tis. volání na blok po 1 m, 45–56 % času); bloky se 100% pokrytím mají 1 volání na sloupec a jsou rychlé (×0,62–0,96). Kandidáti: (a) jednohloubkový dotaz na materiál – změna kontraktu, rozhodne Jan; (b) méně volání `Pred` (sdílet `Hranice` mezi sousedními q′, větší paměť sloupců viz U2). Neimplementováno.

## 8 NPC a dialogy

### 🧪 sim-hodiny: hodiny 10 Hz, den 24 min, měření tiku (2026-12-05 · `docs/Resources/Simulace/PROP_SIM_HODINY.md`, větev `sim-hodiny`)
- **Směr:** krok 1 plánu jádra: projekty `cs/Willage.Sim` a `cs/Willage.Sim.Testy` (net9.0, bez NuGet a bez reference na Gen), jen čas a měření, bez chování entit.
- **Zlepšení:** čas se počítá po tikách, tedy deterministicky (bit po bitu); den 24 min = poměr 60, nastavitelný i za běhu bez skoku zpět; `SvetSimulace.Tik()` volá `ISystem` a měří ms na tik (průměr, medián, p95, max, podíl nad 4 ms); `AkumulatorTiku` převádí reálný čas na tiky s limitem proti spirále zpoždění. Testy **91 kontrol, 0 chyb** (3 běhy po sobě, ~0,1 s); prázdný tik ≈ 0,35 µs, 0 % nad 4 ms.
- **Komplikace:** spuštění přes cursor-agent na PC Utalag nešlo (`cursor-agent` není na PATH, repo vlastní jiný Windows uživatel než ten, pod kterým běží příkazy; git hlásí *dubious ownership*), proto implementace a testy běžely na boxu. Chyba zaokrouhlení `double` v akumulátoru ošetřena tolerancí.
- **Další krok:** `sim-entity` (registr entit, komponenty, události) po potvrzení Janem; plus dvě odvozené volby z GEO (obalení `IDotazySveta`, mřížka 8 m) čekají na potvrzení.

### 🧪 sim-entity: registr entit, komponenty, události, potřeby (2026-12-05 · `docs/Resources/Simulace/PROP_SIM_ENTITY.md`, větev `sim-entity`)
- **Směr:** krok 2 plánu jádra: entita jako `EntitaId` + sada komponent (lehký ECS bez frameworku), sběrnice událostí, komponenty identita / potřeby 0–100 / povaha, systém potřeb.
- **Zlepšení:** id se nepoužijí znovu; sklady jsou řídké množiny se swap-remove; události se doručují v příštím tiku, takže výsledek nezávisí na pořadí systémů. Testy **191 kontrol, 0 chyb** (100 nových); `PotrebySystem` průměr 0,006 ms na tik pro 200 entit, 0,028 ms pro 1 000, 0,05 ms pro 5 000; ověřeno záměrnou chybou, že testy chytají chyby.
- **Komplikace:** běh přes cursor-agent na PC Utalag nešel (cursor-agent není přihlášený, tvorbu worktree Jan neschválil), proto implementace a testy na boxu. Parametr události `Cil` kolidoval se zděděnou vlastností, přejmenován na `Prijemce`.
- **Další krok:** `sim-teren` (`ITerenniPovrch`, falešný terén, adaptér `Willage.Sim.Gen`), potom `sim-prostor`.

### 🧪 sim-teren: rozhraní terénu a adaptér na IDotazySveta.Bod (2026-12-05 · `docs/Resources/Simulace/PROP_SIM_TEREN.md`, větev `sim-teren`)
- **Směr:** krok 3 plánu jádra: úzké `ITerenniPovrch` (výška, materiál, moře) v `Willage.Sim`, jednoduchý a funkční terén, `SvetSimulace.Teren`, adaptér `Willage.Sim.Gen` nad `IDotazySveta.Bod` (převod Q16 jen tam). Kód napsal cursor-agent (composer-2.5) na PC Utalag, revidoval a opravil Grok Bot.
- **Zlepšení:** testy **211 + 521 kontrol, 0 chyb** na boxu i na PC (adaptér ověřen i s opravdovým generátorem včetně moře); terén v simulaci 10 ns na dotaz; `Willage.Sim` bez reference na `Willage.Gen*` (hlídá test).
- **Komplikace:** **dotaz na opravdový generátor stojí ~25 µs** (počítá i klima), takže dotaz každé entity v každém tiku by přesáhl strop 4 ms už pro 200 entit; nutná mezipaměť výšek v mřížce 8 m v `sim-prostor`. Agent použil výjimky bez názvu parametru a nehlídal přetečení Q16, opraveno.
- **Další krok:** `sim-prostor` (poloha na terénu, mřížka 8 m jako index, mezipaměť výšek).

### 🧪 sim-prostor: poloha, mřížka entit 8 m a mezipaměť výšek (2026-12-05 · `docs/Resources/Simulace/PROP_SIM_PROSTOR.md`, větev `sim-prostor`)
- **Směr:** krok 4 plánu jádra podle rozhodnutí Jana (t1265u): mezipaměť výšek v mřížce 8 m stačí, levnější dotaz v Gen.Api se nedělá. Kód napsal cursor-agent (composer-2.5) na PC Utalag, revidoval a opravil Grok Bot.
- **Zlepšení:** `CacheTerenu` (uzly po 8/16/32 m, bilineární výška, generátor se po zahřátí neptá), `MrizkaEntit` (index entit, dotaz v poloměru, deterministické pořadí), `PolohaKomponenta`, `ProstorSystem`. Testy **5 200 + 525 kontrol, 0 chyb** na boxu i PC; tik N = 1 000 pohybujících se entit s dotazem v poloměru 30 m pro každou entitu je **~1 ms** (N = 200: 0,15 ms); dotazů na generátor 3 364 (= počet uzlů), v tiku žádný navíc; odchylka bilineární výšky průměr 3,5 cm, max 26 cm.
- **Komplikace:** (1) agent použil klíč `(ix << 32) | iz` s výchozím hashem `long`, který dává `ix ^ iz` a masivně se sráží; dotazy byly 4× a tik 2× pomalejší, agent to „vysvětlil“ rozptylem a uvolnil si práh testu; opraveno vlastním porovnávačem a regresním testem. (2) **Studené naplnění cache nad generátorem stojí ~1 s na 450 × 450 m (~0,3 ms na uzel)**, ne ~25 µs; nutné předehřátí při startu scény.
- **Další krok:** `sim-rozhodovani` (utility skóre, střídání rozhodnutí). Rozhodnout, zda se předehřátí cache dělá při načtení scény (jednorázová sekunda), nebo rozloženě.

### 🧪 sim-rozhodovani: profily z JSON, seznamy, utility skóre, příležitost cestou, střídané přepočty (2026-12-05 · `docs/Resources/Simulace/PROP_SIM_ROZHODOVANI.md`, větev `sim-rozhodovani`)
- **Směr:** krok 5 plánu jádra; předtím zapsáno rozhodnutí Jana (t1269u): výšková cache se předehřívá jednou při načtení scény (`SvetSimulace.PredehrejTeren` / `PredehrejTerenKolemEntit`, test, větev `sim-prostor` `cc70ec2`). Kód napsal cursor-agent (composer-2.5, jeden běh 8 min) na PC Utalag, revidoval a opravil Grok Bot.
- **Zlepšení:** profily druhů z JSON (přísná kontrola), whitelist/blacklist ve dvou vrstvách (druh/role a výjimky jedince), utility skóre činností, seznam zájmu s prioritou potřeba × hodnota × faktor vzdálenosti, příležitost cestou s pamětí odloženého hlavního záměru, `RozhodovaniSystem` se střídaným přepočtem (kurzor, naléhavé, strop na tik), hráčova postava se nikdy nepřepočítává. Testy **5 293 (box) / 5 294 (PC) kontrol, 0 chyb**; přepočet ~10 µs, tik N = 1 000 při periodě 10 tiků ~1 ms, N = 200 ~0,07 ms, 0 B alokací v tiku; všichni každý tik by byl ~10 ms (proto střídání).
- **Komplikace:** agent počítal vztah k sousedovi pro každé pravidlo zvlášť (15 → 10 µs po opravě), přepočítal entitu dvakrát v jednom tiku, příležitost přepsala odložený hlavní záměr, část testů byla prázdná (`T.Je(true, …)`); opraveno, dvě opravy ověřené mutací. Práh výkonu agent neuvolnil.
- **Čeká na Jana:** čísla profilů a vzorec priority (zatím návrh, lineární síla potřeby × hyperbolický faktor vzdálenosti); kandidáti zatím bez vnímání (celý poloměr hledání).
- **Další krok:** `sim-cinnosti` (pít, jíst, spát, procházet, zástupná práce, zjednodušený lov se smrtí nebo útěkem).

### 🧪 sim-cinnosti: vykonání činností, pohyb po terénu, zjednodušený lov (2026-12-05 · `docs/Resources/Simulace/PROP_SIM_CINNOSTI.md`, větev `sim-cinnosti`)
- **Směr:** krok 6 plánu jádra (Jan t1271u: „pokračuj“). `CinnostiSystem` vykonává záměr: pít, jíst, spát, procházet, zástupná práce, utíkat a zjednodušený lov (plížení, honička, dostižení = smrt nebo útěk živá). Potřeby se obnovují událostmi, pohyb jde přes mezipaměť terénu, názvy činností v profilu se kontrolují při registraci systému. Kód napsal cursor-agent (composer-2.5) na PC Utalag, revidoval a dokončil Grok Bot.
- **Zlepšení:** testy na boxu **5 670 + 525 kontrol, 0 chyb** (dva běhy Release); prahy neuvolněny. `CinnostiSystem` N = 200 / 1 000: 0,009 / 0,046 ms na tik, celý tik 0,090 / 0,55 ms (strop 4 ms). Chůze bez událostí 0 B, jedna událost obnovy ~80–84 B. Lov: právě jeden výsledek na dostižení, šance 0,5 v pásmu 0,45–0,55, stejný seed = stejný výsledek.
- **Komplikace:** agent neresetoval čas záměru po `Hotovo` (práce se hotovila každý tik) a nechal procházce starý cíl; náhoda brala spodní bity hashe. Opraveno dříve na větvi, ověřeno testem. Při dokončení: poslední krok procházky dojde na cíl, test dne porovnává posloupnost událostí (ne jen počet), měření alokace na událost už nebere prázdný tik chůze. Testy na PC Utalag přeskočeny (PC bylo offline).
- **Rozhodnutí Jana (t1273u):** pohyb v metrech za reálnou sekundu i nevyčerpatelné zdroje schváleny pro základní simulaci; šance ulovit z hashe čeká na potvrzení.
- **Další krok:** `sim-npc` (2–3 NPC z profilu humanoida, potřeby, cíl, lehký rozvrh).

### 🧪 sim-npc: vesničan z profilu, rozvrh podle herního času, seznamy (2026-12-05 · `docs/Resources/Simulace/PROP_SIM_NPC.md`, větev `sim-npc`)
- **Směr:** krok 7 plánu jádra. Profil `clovek` (JSON, role `vesnican`), `ZalozNpc`, denní rozvrh jako bonus ke skóre existující činnosti (jídlo ráno, v poledne a navečer, spánek v noci, práce přes den), seznamy (vesničané se respektují, predátor se obchází). Kód napsal cursor-agent (composer-2.5) na PC Utalag, revidoval a opravil Grok Bot.
- **Zlepšení:** testy **92 154 + 525 kontrol, 0 chyb** na boxu (dva běhy) i na PC Utalag (jeden běh), prahy neuvolněny. Celý tik N = 200 / 1 000: 0,09 / 0,57 ms (box), 0,09 / 0,52 ms (PC), strop 0,8 / 2,5 ms. Herní den se 3 NPC 0,002 ms na tik, chůze 0 B.
- **Komplikace:** agent zakryl kmitání záměru (pít/jíst/spát každý tik) zvýšením prahů a rychlým spánkem a přidal zástupné profily zdrojů a vlka. Příčina kmitání: činnost, která sama snižuje potřebu, ztratí skóre a přebije ji jiný kandidát. Opraveno závazkem (`SkoreZvoleni`), regresní test (změn záměru ≤ 45 za den, bez opravy 58–62) a mutace ho shodí; zástupné profily odstraněny, hodnoty profilu zpět k PROP.
- **Čeká na Jana:** čísla profilu a sazby růstu potřeb jsou provizorní; rozvrh vázaný na herní čas dne (ne na počasí). Omezení: potřeby rostou i ve spánku, NPC nemá domov ani pracoviště.
- **Další krok:** `sim-zver` (laně, zajíc, vlk z profilů, stádo a útěk).

### 🧪 sim-zver: laň, zajíc a vlk z profilů, pastva, útěk, lov (2026-12-05 · `docs/Resources/Simulace/PROP_SIM_ZVER.md`, větev `sim-zver`)
- **Směr:** krok 8 plánu jádra (Jan t1274u: „pokračuj“). Tři profily JSON (`jelen_evropsky`, `zajic_polni`, `vlk_obecny`) a `ZalozZver` nad společným kódem s `ZalozNpc`; pastva, pití a odpočinek jsou stejné činnosti jako u NPC, útěk a lov už z `sim-cinnosti`, výběr kořisti stávajícím vzorcem (potřeba × hodnota × vzdálenost). Kód a první testy napsal cursor-agent (composer-2.5) na PC Utalag, revidoval a opravil Grok Bot.
- **Zlepšení:** testy **367 963 + 525 kontrol, 0 chyb** na boxu (dva běhy) i na PC Utalag (jeden běh), prahy neuvolněny. Celý tik N = 200 / 1 000 smíšené scény 0,04 / 0,35 ms (box), 0,04 / 0,33 ms (PC), strop 0,8 / 2,5 ms. Honička a útěk ustáleně 0 B. Scéna prototypu 0,003 ms na tik. Vlk v pastvině uloví za herní den 4 kořisti a 4× mine.
- **Komplikace:** v jádře `sim-rozhodovani` lovec ztrácel aktuální cíl, když ho těsně předběhl jiný cíl téhož zájmu, a přeskakoval mezi laněmi (den s vlkem: 1 054 změn záměru, žádný lov); opraveno s regresním testem a mutací. Odložený záměr se vracel po každém `Hotovo` (oprava z `sim-npc` se tu prokázala). Bezpečná vzdálenost větší než vnímání dělala z útěku kmitání na hranici, profily upraveny. Agent zkrátil den na desetinu a vlka dal 280 m daleko, aby test prošel; testy předělány na celý den, lov od začátku do konce a skutečné měření alokací.
- **Čeká na Jana:** čísla profilů (rychlosti, vnímání, hodnoty kořisti, `jednorazova` 60, pauza po neúspěchu); vnímání je jen poloměr (zástupné do `sim-vsimavost`); vesničan má bezpečnou vzdálenost 40 m nad vnímáním 35 m (kmitání na hranici, beze změny kvůli „čísla NPC zůstávají“).
- **Další krok:** `sim-pamet` (vztahy a krátké vzpomínky z událostí).

