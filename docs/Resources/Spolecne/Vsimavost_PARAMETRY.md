# Společný blok: Všímavost

Stav: **návrh schématu**. Rozhodnutí Jana t1248 / t1249 (2026-12-04). Rozpracovává modul `vnimani` z [katalogu modulů](Moduly_PARAMETRY.md); tenhle soubor ho v katalogu neopakuje jako druhý systém. Konkrétní čísla (rádiusy, úhly, procenta, prahy) **doplnit později**.

Platí pro **všechny živé bytosti** — zvěř, NPC, lidi i hráče — se **stejným jádrem**. Liší se jen **parametry podle druhu** (a hloubka u jedince), ne tím, že by jedna bytost měla jiný mechanismus.

Rostliny tento blok nemají.

Fáze zapojení v katalogu zůstává **fáze 2**. To říká, kdy se modul zapojí do hry, ne že by platil jen pro některé tvory. Zda už vstoupí do [prvního prototypu vesnice](../Simulace/PROP_SIMULACE_VESNICE.md), je otevřená otázka.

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

**Návrh, čeká na potvrzení:** síla podnětu roste s **hloubkou překrytí** rádiusů — na okraji je slabá, blízko silná. Tímhle zápisem to není schválené pravidlo, jen návrh k potvrzení. Číselný převod překrytí na sílu sem nepatří.

## Pasivní a aktivní všímavost

- **Pasivní všímavost** je základní procento, upravené korekcemi. Bytost v klidu vnímá okolí, aniž by na to vynakládala činnost.
- **Aktivní všímavost** je soustředění na smysl nebo směr. Dává bonus k postřehu, ale bytost mezitím **nedělá jinou činnost**.

Hodnota základního procenta a výše bonusu se doplní později.

## Podezření

Detekce **neprobíhá hodem kostkou v každém tiku**. Místo toho má bytost **ukazatel podezření**: podněty ho plní, časem klesá.

Při překročení prahů následují reakce (prahy bez čísel, doplnit později):

1. **Klid** — pasivní všímavost, bytost se věnuje své činnosti.
2. **Podezření** — zastaví se, zvedne hlavu, otočí se, přejde do aktivního vnímání.
3. **Zjištěno** — útěk, nebo obrana.

Přechod není automaticky odhalení: i v aktivním vnímání může podnět zůstat pod prahem „zjištěno“.

## Příklad (vlk a laň)

Příklad, ne nový druh. Laň tu zastupuje jelena evropského, který v [Živočiších](../Zivocichove/_PARAMETRY.md) už je.

Vlk jde tak, aby vítr foukal **od laně k němu**, a plíží se (tišší zvuk, nižší viditelnost, pomalejší pohyb). Laň v klidu používá jen **pasivní** postřeh. Když něco zachytí (protnutí vstupů a výstupů naplní podezření), přejde do **aktivního** vnímání a otočí se. I tak je šance, že si vlka nevšimne — překrytí může být jen okrajové, nebo podezření nestoupne až k prahu „zjištěno“.

## Vazby

- → [Moduly](Moduly_PARAMETRY.md): tento blok je rozpis modulu `vnimani`.
- → [Popis tvora](Tvor_PARAMETRY.md): stejné jádro u zvěře, humanoida, nestvůry i postavy; parametry podle druhu.
- → [Živá bytost](ZivaBytost_PARAMETRY.md): stavy a povaha můžou všímavost později ovlivnit; není to druhý seznam potřeb.
- → [Činnosti](Moduly_PARAMETRY.md) a [pohyb](Moduly_PARAMETRY.md): plížení, běh a zastavení jako korekce a reakce.
- → [Prostředí](../Prostredi/_PARAMETRY.md): vítr (směr a síla) jako korekce pachu; světlo souvisí s viditelností.
- → [PROP simulace vesnice](../Simulace/PROP_SIMULACE_VESNICE.md): schválený návrh vnímání; zapojení do prvního prototypu je otevřené.

## Otevřené otázky

1. **Návrh, čeká na potvrzení:** síla podnětu podle hloubky překrytí rádiusů (viz výše).
2. Výchozí rádiusy, úhel a dosah zraku, základní procento, bonus aktivního vnímání a prahy podezření — až později, bez čísel teď.
3. Má se všímavost zapojit už v [prvním prototypu vesnice](../Simulace/PROP_SIMULACE_VESNICE.md), nebo až po ověření potřeb a pohybu?
4. Stačí u větru jednoduchý stav prostředí (směr a síla), nebo až spolu s širším počasím?
