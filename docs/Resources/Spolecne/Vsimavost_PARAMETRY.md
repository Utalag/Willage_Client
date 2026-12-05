# Společný blok: Všímavost

Stav: **návrh schématu**. Rozhodnutí Jana t1248–t1257 (2026-12-04). Rozpracovává modul `vnimani` z [katalogu modulů](Moduly_PARAMETRY.md); tenhle soubor ho v katalogu neopakuje jako druhý systém. Konkrétní čísla (rádiusy, úhly, procenta, prahy) **doplnit později**.

Platí pro **všechny živé bytosti** — zvěř, NPC, lidi i hráče — se **stejným jádrem**. Liší se jen **parametry podle druhu** (a hloubka u jedince), ne tím, že by jedna bytost měla jiný mechanismus.

Rostliny tento blok nemají.

Fáze zapojení v katalogu zůstává **fáze 2**. To říká, kdy se modul zapojí do hry, ne že by platil jen pro některé tvory. **Rozhodnuto (t1250):** všímavost patří už do [prvního prototypu vesnice](../Simulace/PROP_SIMULACE_VESNICE.md).

## Výstupy a vstupy

Každá bytost má sadu **výstupů** (co ze sebe vydává) a sadu **vstupů** (čím vnímá okolí).

**Výstupy**

- rádius **pachu**
- rádius **zvuku**
- **viditelnost** — skládá se z velikosti, pohybu, světla a krytí

**Vstupy**

- rádius **čichu**
- rádius **sluchu**
- **zrak** jako výseč: má úhel a dosah; **za zády bytost nevidí**

Výchozí hodnoty bere druh; jedinec je může mít upravené (činnost, stav, později třeba zranění). Čísla sem nepatří.

## Korekce

Výstupy (a tím i to, jak snadno jde bytost zachytit) upravuje situace:

- **Činnost.** Plížení ztiší zvuk a sníží viditelnost, ale bytost zpomalí. Běh zvýší hluk.
- **Vítr.** Rádius pachu natahuje **po směru větru** a **proti větru** ho zkracuje. Směr a síla větru přicházejí z [prostředí](../Prostredi/_PARAMETRY.md).

Další korekce (třeba déšť, terén, krytí nad rámec viditelnosti) se tady nerozhodují.

## Ověření

Ověření nastane, když se **výstup jedné bytosti protne s odpovídajícím vstupem druhé**:

- pach s čichem
- zvuk se sluchem
- viditelnost se zrakem

Dokud se příslušné rádiusy (nebo výseč zraku) neprotnou, podnět z toho smyslu nevznikne. Bytost tedy není vševědoucí: záleží na vzdálenosti, směru, činnosti a větru.

**Rozhodnuto (t1256):** síla podnětu roste s **hloubkou překrytí** rádiusů — na okraji je slabá, blízko silná. Číselný převod překrytí na sílu se doplní později.

## Pasivní a aktivní všímavost

- **Pasivní všímavost** je základní procento, upravené korekcemi. Bytost v klidu vnímá okolí, aniž by na to vynakládala činnost.
- **Aktivní všímavost** je soustředění na smysl nebo směr. Dává bonus k postřehu, ale bytost mezitím **nedělá jinou činnost**.

Hodnota základního procenta a výše bonusu se doplní později.

## Podezření

Detekce **neprobíhá hodem kostkou v každém tiku**. Místo toho má bytost **ukazatel podezření**: podněty ho plní, časem klesá.

Při překročení prahů následují stupně pozornosti (prahy bez čísel, doplnit později):

1. **Klid** — pasivní všímavost, bytost se věnuje své činnosti.
2. **Podezření** — zastaví se, zvedne hlavu, otočí se, přejde do aktivního vnímání.
3. **Zjištěno** — pak záleží na [seznamech](#seznamy): u hrozby typicky útěk nebo obrana, u obezřetnosti opatrnost, u známého klid, u aktivního zájmu soustředění a sledování cíle.

Přechod není automaticky odhalení: i v aktivním vnímání může podnět zůstat pod prahem „zjištěno“. Jaký tón reakce nastane, určují seznamy níže, ne samy prahy.

## Příklad (vlk a laň)

Příklad, ne nový druh. Laň tu zastupuje jelena evropského, který v [Živočiších](../Zivocichove/_PARAMETRY.md) už je.

Hladový vlk má laň v **aktivním seznamu zájmu**, jde tak, aby vítr foukal **od laně k němu**, a plíží se (tišší zvuk, nižší viditelnost, pomalejší pohyb). Laň v klidu používá jen **pasivní** postřeh. Když něco zachytí (protnutí vstupů a výstupů naplní podezření), přejde do **aktivního** vnímání a otočí se. I tak je šance, že si vlka nevšimne — překrytí může být jen okrajové, nebo podezření nestoupne až k prahu „zjištěno“. Když ho zjistí a vlk je na jejím blacklistu, reakce je ohrožení (útěk).

## Seznamy

Každá entita má **tři seznamy**: **whitelist** (bezpečí, klid), **blacklist** (ohrožení) a **seznam zájmu** (cíle). První dva určují tón reakce, třetí to, za kým nebo za čím bytost jde, když má důvod.

### Whitelist a blacklist

**Rozhodnuto (t1250).** Seznam neříká, zda bytost toho druhého vnímá, ale **jak na něj zareaguje**, když ho zachytí:

- na protějšek na **whitelistu** reaguje **klidem a pohodou**;
- na protějšek na **blacklistu** reaguje **ohrožením**;
- na **nezařazeného** reaguje **obezřetností**.

Tím se má vyloučit zbytečné plašení a zbytečné vyhledávání. Srny (příklad stádní zvěře; v katalogu je jelen) se navzájem neplaší. Vesničané se ve vesnici pohybují volně, nevšímají si jeden druhého jako ohrožení a nevyhledávají se jen proto, že se potkali.

Když se vesničan z nějakého důvodu chce **určité osobě vyhnout**, spustí se **strach, vyhýbání a obezřetnost**. To je reakce k tomu jedinci, ne ke všem vesničanům.

**Whitelist a blacklist jsou stabilní.** Mění se hlavně **aktivní zájem podle potřeb** (viz níže), ne tyto dva seznamy.

**Rozhodnuto (t1256)** (tři body ke seznamům):

1. **Vnímání běží dál u všech.** Seznam určuje jen reakci, ne to, jestli se překrytí vstupů a výstupů vůbec počítá. Whitelist **neplní** ukazatel podezření, nezařazený ho plní **normálně**, blacklist **zrychleně**.
2. **Dvě vrstvy seznamů.** Výchozí pravidla podle **druhu nebo skupiny** (srna má na whitelistu srny, vesničan vesnici, laň má na blacklistu vlka) a **výjimky pro konkrétní jedince**.
3. **Paměť a vztahové hodnoty** posouvají jedince mezi seznamy: **náklonnost** na whitelist, **hněv** nebo **strach** na blacklist. Vazba na tenkou paměť z [PROP](../Simulace/PROP_SIMULACE_VESNICE.md) a z poznámek k AI; čísla prahů sem nepatří.

### Seznam zájmu

**Rozhodnuto (t1251 / t1252).** Třetí seznam jsou **cíle**. Zapíná se **podle potřeb**. Položka v něm může být aktivní, nebo neaktivní:

- Hladový vlk má aktivní **kořist**, soustředí na ni vnímání a loví.
- Najedený vlk má kořist **neaktivní** a reaguje na ni jako na **nezařazeného** (obezřetnost, ne lov).
- Whitelist vlka tvoří **družka a smečka** — to je stálé bezpečí, ne cíl lovu.

Cíle v seznamu mají **priority**. U lovce v něm může být zároveň laň, prodejce i manželka. Primárně jde na lov, ale když cestou potká manželku nebo prodejce, zastaví se, vyřídí, co potřeboval, a pokračuje dál, **nebo se priority přehodnotí**.

**Rozhodnuto (t1256):**

1. Priorita cíle se počítá ze **síly potřeby**, **hodnoty cíle** a **vzdálenosti**. Přesný vzorec a váhy až později, teď bez čísel. **Rozhodnuto (t1270u):** vzorec je lineární síla potřeby × hodnota cíle × hyperbolický faktor vzdálenosti (`1 / (1 + d / polovicniVzdalenostM)`), čísla (hodnoty, váhy, polovina vzdálenosti) jsou v JSON profilech druhů, ne v kódu.
2. **Příležitost cestou:** krátká věc se vyřídí, pokud hlavní cíl nespěchá. Rozdělaný hlavní cíl si entita **pamatuje** a vrátí se k němu. Při změně priorit se hlavní cíl **odloží**, nebo **zahodí**.
3. Délka „krátké věci“ je **parametr**; číslo se doplní později.

**Rozhodnuto (t1254 / t1255 / t1256):** stádo nebo smečka je **dočasný stav podle rádiusu** a v určitých případech se bere jako **jedna entita se svou nebezpečností**, která vychází z **lokálních bonusů členů**. Predátor podle ní zvažuje, jestli je skupina bezpečná kořist, nebo riziko, které ho odradí. V [první scéně](../Simulace/PROP_SIMULACE_VESNICE.md) je skupinka **3–4 laní**, takže stádovost **patří do prototypu**. Rozpis je u [stádovosti](../Zivocichove/_PARAMETRY.md#stádovost-a-nebezpečnost-skupiny).

**Rozhodnuto (t1256):** dva kusy na vzájemném whitelistu jsou v rádiusu soudržnosti **propojené**, skupina je řetěz propojených (souvislá komponenta). Predátor porovnává nebezpečnost skupiny se **svou silou** a **ochota riskovat roste s hladem**; to vstupuje do **priority v seznamu zájmu**. Když si jeden člen všimne nebezpečí, **upozorní ostatní ve skupině** (sdílený poplach). Čísla práhů a dosahu až později.


## Hráčova postava

**Rozhodnuto (t1253).** Hráčova postava má **stejné principy vnímání** jako ostatní živé bytosti (stejné jádro, parametry podle druhu a jedince). **Rozhoduje se sama**, takže modul `rozhodovani` se u ní **nepoužije**.

Dostává **stejné informace** jako bytost ve všímavosti, i kdyby jen vizuálně. Entita, kterou postava herně **nevnímá** (třeba plížící se vlk, kterého si nevšimla), se hráči **nezobrazí**. Nejde o úplný přehled scény; obraz hráče drží to, co postava skutečně zjistila.

Rozsah a začlenění do prototypu jsou v [PROP simulace vesnice](../Simulace/PROP_SIMULACE_VESNICE.md).

## Vazby

- → [Moduly](Moduly_PARAMETRY.md): tento blok je rozpis modulu `vnimani`.
- → [Popis tvora](Tvor_PARAMETRY.md): stejné jádro u zvěře, humanoida, nestvůry i postavy; parametry podle druhu.
- → [Živá bytost](ZivaBytost_PARAMETRY.md): stavy a povaha můžou všímavost později ovlivnit; není to druhý seznam potřeb.
- → [Činnosti](Moduly_PARAMETRY.md) a [pohyb](Moduly_PARAMETRY.md): plížení, běh a zastavení jako korekce a reakce.
- → [Prostředí](../Prostredi/_PARAMETRY.md): vítr (směr a síla) jako korekce pachu; světlo souvisí s viditelností.
- → [PROP simulace vesnice](../Simulace/PROP_SIMULACE_VESNICE.md): všímavost je v prvním prototypu (t1250); tři seznamy (t1250–t1252) a návrhy k potvrzení; [hráčova postava](#hráčova-postava) (t1253).
- → [Stádovost a nebezpečnost skupiny](../Zivocichove/_PARAMETRY.md#stádovost-a-nebezpečnost-skupiny): dočasná skupina podle rádiusu a nebezpečnost z lokálních bonusů; propojení přes whitelist, priority zájmu a sdílený poplach (t1254–t1256, v prototypu u skupinky laní).
- → modul `pamet` (katalog, tenká verze v prototypu): vztahové hodnoty posouvají jedince mezi seznamy (t1256).

## Otevřené otázky

1. **Rozhodnuto (t1256):** síla podnětu podle hloubky překrytí rádiusů (viz výše). Číselný převod až později.
2. Výchozí rádiusy, úhel a dosah zraku, základní procento, bonus aktivního vnímání a prahy podezření — až později, bez čísel teď.
3. **Rozhodnuto (t1250):** všímavost patří už do [prvního prototypu vesnice](../Simulace/PROP_SIMULACE_VESNICE.md).
4. Stačí u větru jednoduchý stav prostředí (směr a síla), nebo až spolu s širším počasím?
5. **Rozhodnuto (t1256):** vnímání běží u všech a seznam mění jen reakci a plnění podezření (whitelist neplní, nezařazený normálně, blacklist zrychleně); dvě vrstvy seznamů (druh / skupina a výjimky jedinců); paměť a vztahy posouvají jedince mezi seznamy.
6. **Rozhodnuto (t1256):** priorita v seznamu zájmu ze síly potřeby, hodnoty cíle a vzdálenosti; příležitost cestou a paměť rozdělaného hlavního cíle; délka „krátké věci“ je parametr bez čísla.
7. **Rozhodnuto (t1253):** hráčova postava sdílí principy vnímání, ale ne rozhodování; herně nevnímaná entita se hráči nezobrazí (viz [výše](#hráčova-postava)).
8. **Rozhodnuto (t1254 / t1255 / t1256):** dočasná skupina podle rádiusu patří do prototypu (skupinka 3–4 laní); nebezpečnost skupiny vychází z lokálních bonusů členů; predátor podle ní zvažuje kořist proti riziku. Propojení přes vzájemný whitelist (řetěz / souvislá komponenta); porovnání se silou a hlad v prioritách seznamu zájmu; sdílený poplach ve skupině. Viz [stádovost](../Zivocichove/_PARAMETRY.md#stádovost-a-nebezpečnost-skupiny).
