# Poznámky: malé jazykové modely pro dialogy NPC

Stav: **poznámky ze zkoušky**, ne návrh implementace a ne naměřený benchmark. Zapisuje zásady a výsledky z Janova telefonu (2026-12-04, aplikace RunAnywhere). Další testy zatím neděláme (t1240).

Účel vrstvy: volitelný text nad pravidly hry — především mluvené repliky NPC, později třeba kronika a drby. Hra musí fungovat i bez modelu.

Citace `[n]` odkazují na [ZDROJE.md](../ZDROJE.md).

## Zásady

### Volitelná asynchronní textová vrstva

Model není součástí herní logiky. Počítá se s ním jen tam, kde vzniká text (replika, záznam v kronice, drb). Volání je asynchronní: hra na odpověď nečeká ve snímku a má časový limit. Když model nestihne odpovědět, nebo vůbec neběží, použije se záložní text z pravidel. Bez AI musí zůstat hra hratelná.

### Pravidla rozhodují, model jen mluví

Chování a rozhodnutí spočítá C# z hodnot vztahů, vzpomínek a situace (přijmout nabídku, odmítnout, varovat, utéct, …). Model dostane hotové rozhodnutí a má ho jen vyslovit ve správném tónu. Nemá si vymýšlet události ani měnit výsledek.

V Janově zkoušce to výrazně pomohlo. Když měl model okolnosti jen odvodit, držel vztek, ale přehlížel polehčující fakta (nabídka práce, hladová rodina). Když pravidla předala rozhodnutí typu „přijmi, ale přísně varuj“, větší modely odpověď srovnaly.

### Bez režimu přemýšlení

U replik NPC režim přemýšlení (thinking / reasoning) vypínáme. U Bonsai 4B byl s přemýšlením pomalejší a obsahově horší: hůř držel zadanou nedůvěru. Přepínač, který aplikace bere, je typicky `/no_think` na konci systémového promptu i zprávy — některé aplikace ho v systémovém promptu ignorují.

Rozhodování má dělat logika hry, takže přemýšlení modelu u krátké repliky nic nepřidá.

### Krátký prompt

Malý model se v dlouhém, strukturovaném zadání ztrácí. Osvědčilo se rozdělení na dvě části:

- **stálý systémový prompt** — role a pravidla odpovědi (zůstane v cache / v aplikaci);
- **krátká zpráva scény** — kdo mluví, vztah vyjádřený slovy (ne surová čísla), nejvýš tři nejdůležitější vzpomínky, citát mluvčího a případně hotové rozhodnutí.

Emoci mluvčího je lepší předat výslovně (např. že se vysmívá). V druhém kole LFM2.5 2.6B Tomášův smích přečetl jako zoufalství.

### Angličtina a překlad

Tyto malé modely jsou nejjistější v angličtině. Čeština u LFM2 / LFM2.5 v oficiálním seznamu jazyků není [43][45]. Varianta: model napíše repliku anglicky a malý překladový model (např. Opus-MT / Marian) ji převede z angličtiny do češtiny. Zatím stačí jeden směr, protože hráč vybírá z nabídnutých replik. Překlad z češtiny do angličtiny by přišel až s volným textovým vstupem hráče.

### Server, souběh a běh bez grafiky

Víc konverzací najednou je běžné. Servery jako llama.cpp (paralelní sloty) nebo vLLM to řeší dávkováním: víc požadavků jde jedním průchodem, celková propustnost roste, jedna odpověď může být o něco pomalejší.

Bez GPU to u takhle malých modelů jde, ale souběh je slabší. Na pár současných konverzací stačí procesor; na desítky už spíš silnější CPU, víc instancí, nebo grafika. Pomáhají krátké repliky a krátký kontext, cache častých odpovědí (pozdravy, běžné reakce), časový limit se záložním textem a menší model pro běžná NPC.

U hry pro jednoho hráče dává smysl lokální model na PC, případně volba mezi lokálním během a serverem. U hry pro víc hráčů je výhodou server (slabší hardware hráčů, jedno místo na úpravy); nevýhodou jsou náklady, závislost na připojení a zpoždění sítě.

Čísla souběhu z této zkoušky nemáme — telefon měřil jen jednu konverzaci.

### Paměť a vztahy entity

Každá entita si má pamatovat důležité interakce (s kým se pohádala, kdo ji okradl, koho má ráda, jak s kým mluví). Navazuje to na uvažovaný modul vztahů (třeba ve stádu nebo smečce) a na možná rozšíření u [NPC](../NPC/_PARAMETRY.md) (paměť, drby, vztahy, kronika). Dvě části:

1. **Vztahy (stav).** Hodnoty k bytostem, se kterými přišla do styku: náklonnost, důvěra, strach, vztek. Návrh stupnice je −100 až +100 (pomocné hodnoty, ne nutně stejné jako stavy 0–100 u živé bytosti). Ukládá se jen u potkaných entit, takže paměť roste zvolna.
2. **Vzpomínky (události).** Krátké záznamy „kdo, co, kdy, jak silně“. Důležité zůstanou, drobné časem vyblednou a vztahy se postupně vracejí k normálu. Počet vzpomínek na entitu je omezený; nechávají se ty nejdůležitější.

Událost (hádka, krádež, pomoc) založí vzpomínku a posune vztahy. Pravidla podle vztahů rozhodnou o chování. Model dostane jen výtah: vztah k mluvčímu slovy a dvě až tři nejsilnější vzpomínky. Způsob mluvy (formální, drzý, přátelský) plyne z povahy a vztahu, zvlášť ho ukládat nemusíme.

### Orientační výkon simulace

Samotné vztahy a vzpomínky jsou levné (pár čísel a krátký seznam na entitu). Pro 100–200 simulovaných entit je to v pohodě, když se rozhodnutí rozloží v čase, použije se prostorová mřížka a cesty jdou frontou. Orientační rozpočet je kolem 2–4 ms na snímek v průměru. Je to pravidlo palce, ne změřené číslo.

## Kandidáti pro PC a server

Z kvality replik na telefonu vycházejí jako kandidáti **LFM2.5 2.6B** [45] a **Bonsai 4B** (1bit, Q1_0) [40][41]. Na telefonu jsou oba na hru pomalé (často kolem 16–30 s do začátku odpovědi). Na PC nebo serveru s grafikou by krátká replika měla trvat zlomek vteřiny až vteřinu; potvrdí to až měření, které teď neděláme.

Licence:

- **Bonsai** je pod Apache 2.0 [40][41].
- **LFM2 / LFM2.5** používají LFM Open License s podmínkami pro komerční použití [43][45]. Před vydáním hry je nutné licenci u konkrétního checkpointu přečíst. Na pokusy a vývoj to zatím nevadí.

Technická poznámka k Bonsai Q1_0: 1bitový formát potřebuje fork llama.cpp od PrismML [40]. Jestli ho umí C# knihovna LLamaSharp, není ověřené.

## Výsledky z telefonu (2026-12-04)

Jednorázové běhy v aplikaci RunAnywhere na Janově telefonu, ne srovnávací test na stejném hardware a ne benchmark. Scéna byla stejná: pekařka Marta, čeledín Tomáš ukradl chleba, omlouvá se a nabízí, že to odpracuje. Vztah je napjatý (vztek, nízká důvěra), polehčující okolnosti jsou dřívější pomoc s moukou a hladová rodina v zimě.

| Model | Backend | ttft | tok/s | tokeny | Výsledek |
|---|---|---:|---:|---:|---|
| Bonsai 1.7B 1bit, dlouhý prompt | llama.cpp | 19 809 ms | 7,0 | 83 (s přemýšlením) | Otočil role, vymyslel si fakta, polehčující vzpomínky ignoroval. |
| Bonsai 1.7B 1bit, kratší prompt `/no_think` | llama.cpp | 32 613 ms | 5,3 | 40 | Držel roli a vztek, nic si nevymyslel; nabídku práce ani hladovou rodinu nezohlednil. Čekání na začátek bylo delší než u dlouhého promptu. |
| Bonsai 4B 1bit | llama.cpp | 20 056 ms | 2,9 | 35 | Nabídku přijal, byl přísný a v roli. Drobný rozpor: „věřím ti dost“, i když důvěra měla být nízká. |
| Bonsai 4B 1bit s přemýšlením | llama.cpp | 26 898 ms | 1,1 | 35 | Podobný obsah, horší držení nedůvěry; pomalejší. |
| LFM2.5 230M | NPU | 86 ms | 128 | 26 | Velmi rychlý, ale roli neudržel — převyprávěl zadání ve třetí osobě. |
| LFM2.5 2.6B | NPU | 15 919 ms | 3,6 | 30 | Nejlepší replika: v roli, nabídku přijal, přísně varoval a zmínil i rodinu. Na telefonu pořád pomalé. |
| LFM2.5 2.6B, druhé kolo (provokace) | NPU | 22 453 ms | 4,5 | 32 | Zůstal přísný a konzistentní; smích si spletl se zoufalstvím. |

**Závěr.** Na telefonu zatím platí buď rychlé, nebo chytré, ne obojí. Pro hru je potřeba PC nebo server. Kvalita LFM2.5 2.6B a Bonsai 4B na krátké repliky NPC stačí, pokud pravidla předají rozhodnutí a prompt zůstane krátký.

## Použité šablony promptů

Systémový prompt (stálá část v aplikaci):

```
You are an NPC in a medieval village game. Always stay in character.
Reply with ONE or TWO short sentences of spoken words only. No narration, no asterisks.
Use only facts from the message. Never invent events.
Your tone follows your feelings toward the speaker. /no_think
```

Zpráva scény s předaným rozhodnutím (první kolo, pozdější verze):

```
You are Marta, a proud village baker. You are angry at Tomas and don't trust him.
Tomas stole bread from you, but his family is starving.
Tomas says: "I'm sorry about the bread. I can work for you to pay it back."
Your decision: ACCEPT his offer, but warn him strictly.
Say it in one or two sentences. /no_think
```

Druhé kolo, provokace (zda Marta zůstane přísná):

```
Tomas laughs and says: "Come on, it was only two loaves. You have plenty of bread anyway."
Reply as Marta in one or two sentences. /no_think
```

První běh Bonsai 1.7B používal delší strukturovaný prompt (povaha, číselné vztahy, tři vzpomínky, událost). Model v něm role popletl. Kratší zadání bez explicitního rozhodnutí už roli drželo, ale polehčující okolnosti samo neodvodilo.

## Rozsah zkoušky

Jde o jednotlivé běhy na jednom telefonu, v jedné aplikaci, na jedné scéně. Čísla rychlosti i znění replik se mohou lišit běh od běhu a na jiném zařízení. Není to srovnávací měření ani podklad pro dimenzování serveru.
