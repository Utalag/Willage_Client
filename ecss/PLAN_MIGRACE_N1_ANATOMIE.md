# Plán migrace N1: vnořená anatomie v katalogu ECSS

Stav: celá migrace N1.0 až N1.8 implementovaná 2026-12-16 na
větvi `ecss-n1-anatomie`, viz sekce 10, 11 a 12. Verdikt auditu
N1.8: připraveno k merge, merge zpět i na main jen na Janovo
slovo. Vychází z rozhodnutí Jana 2026-12-16: **N1 vnořeně
v katalogu podle doporučení, připravit plán migrace jako samostatný
krok, kód zatím neměnit.** Jan dále rozhodl 2026-12-16: **herní
fáze je poslední v rámci N1.** Katalogové bloky N1.0 až N1.4
a diagram N1.7 jdou první, herní bloky N1.5 a N1.6 nakonec téže
migrace a rozhodnutí D1 se dělá až před herní fází, ne před
implementací. Rozhodnutí D2 až D7 pro katalogovou část Jan
schválil 2026-12-16, zapsaná jsou v sekci 8. Implementace začne
až po Janově pokynu, prvním blokem N1.0. Merge na main jen na
Janovo slovo.

Zdroje: [DATOVY_MODEL_ECSS.md](DATOVY_MODEL_ECSS.md) sekce 2.9
(hlava), 2.10 (anatomie celého těla) a 2.11 (mapovací tabulka
a refaktor názvů), [KONCEPT_ECSS.md](KONCEPT_ECSS.md),
[PLAN_ECSS_REZ2.md](PLAN_ECSS_REZ2.md) rozhodnutí R2-14 až R2-27.
Značky: **(o)** ověřeno v repu při psaní plánu na větvi
`ecss-konsolidace` (8af96f5), **NÁVRH** je doporučení, ne rozhodnutí.

## 0. Cíl a rozsah

Cíl: katalogová anatomie přejde z plochého seznamu částí na
vnořené objekty těla s entitami uvnitř. Katalog drží úplnou
strukturu; herní datový balíček se z ní skládá plochý podle
potřeby hry. Počet entity je na jeden objekt, takže hydra má oči
dopočtem a ztráta hlavy odebere její entity sama od sebe, bez
ručních celkových počtů a dodatečných pravidel ztráty.

V rozsahu:

- slovník anatomie v modelu: skupiny objektů, povolené entity,
  varianty, funkce, typy úchopu, kódy obrany;
- tvar profilu anatomie v katalogu a jeho 5 profilů
  (`clovek`, `clovek_lidsky_strop`, `vlk_obecny`,
  `jelen_evropsky`, `zajic_polni`) (o);
- jádro ECSS: typy, načítání JSON, validátor, dopočty úchopu
  a volných částí;
- adaptér: plochý herní export, generátor presetů, otisk vstupů,
  regenerace generovaných presetů a přehledu škál;
- Organismus: herní tvar profilu anatomie a zápis veřejného
  povrchu v `organismus/ZASADY_API.md`;
- generátor diagramu anatomie a jeho výstupy;
- testy ECSS a Organismu, skeptické review po každém bloku.

Mimo rozsah (samostatné kroky, N1 je jen nesmí zablokovat):

- kalibrace hodnot anatomie, parametry orgánů (`eye_*`, `ear_*`),
  schopnosti a podmínky entit do hloubky; tvar dat pro ně má
  volitelná pole, hodnoty se v N1 nezadávají;
- číselný model zbraně a obrany (A5), vzorce letu a plavání (A4),
  segmentace trupu a vnitřní orgány (A2), regenerace (A8),
  chobot (A9);
- zrušení deklarovaného počtu úchopových částí (A10); v N1 zůstává
  a validuje se proti novému dopočtu;
- přepnutí testů Organismu na generované presety; to je Janovo
  samostatné rozhodnutí po srovnání F2.3;
- nové druhy katalogu (hydra a kerberos jsou jen testovací
  fixture tvaru, ne katalogová data).

## 1. Výchozí stav (o)

- Model `ecss-model-2a-2`, katalog `ecss-katalog-2a-2`, adaptér
  `ecss-adapter-willage-2b-3` (o). Slovník anatomie v
  `ecss/model/model.json`: 12 typů částí (`hlava`, `ruka`, `noha`,
  `kridlo`, `ocas`, `chapadlo`, `oko`, `ucho`, `usta`, `drap`,
  `ploutev`, `roh`), 5 funkcí, 6 typů úchopu, 4 kódy obrany.
  Trup chybí, hlava je v každém profilu jediná vitální část.
- Profil je plochý na všech třech místech: katalog
  (`AnatomyPart(Type, Count, Functions, IsVital, DefenseCode,
  provenience)` v `cs/Willage.Ecss/Anatomy.cs`), generovaný preset
  (`AnatomyPart[]` v `PresetGenerator.cs`) a hra
  (`SpeciesAnatomyPart` a `SpeciesAnatomyProfile` v Organismu,
  veřejný povrch 122 typů podle `organismus/ZASADY_API.md`).
  Žádný modul Organismu profil zatím nečte.
- Validátor má staré typy natvrdo (`EcssValidator.cs`): párové
  části `oko/ucho/ruka/noha/kridlo/ploutev`, hlava proti `usta`,
  dosah zraku bez `oko`, sluch bez `ucho`, křídla proti hmotnosti.
- Volné části počítá jediné místo `EcssAnatomy.FreePartCount`:
  minimum z deklarovaného počtu úchopových částí a součtu částí
  s funkcí `uchop` bez funkce `pohyb` (R2-17, R2-27). Vlk má úchop
  přes `usta` a volné části 1; člověk přes `ruka` 2; jelen a zajíc
  0. Když se `usta` přesunou na entitu a dopočet entity nezahrne,
  vlkovi volné části spadnou z 1 na 0. To je hlavní regresní riziko
  migrace.
- U jelena je `roh` 2, ve skutečnosti parohy. Oprava je změna dat,
  ne přejmenování.
- Otisk vstupů zahrnuje slovník anatomie i části profilů
  (`EcssFingerprint.cs`), takže migrace otisk záměrně změní.
  Goldeny a hashe Organismu profil nečtou a změnit se nesmí;
  kdyby se změnily, je to stop a hlášení Janovi, ne regenerace.

## 2. Cílový vnořený tvar katalogové anatomie

### 2.1 Slovník v modelu

Slovník zůstává data modelu, ne výčet v kódu (R2-15, R2-21).
Klíče česky bez diakritiky, parametry anglicky `snake_case`,
herní parametry PascalCase (sekce 2.11 datového modelu).

```json
"anatomy": {
  "object_groups": [
    { "key": "hlava", "allowed_entities": ["oci", "usi", "nos",
      "usta", "zuby", "zobak", "rohy", "parohy", "vibrisy"],
      "variants": ["standardni"] },
    { "key": "trup", "allowed_entities": ["povrch_tela"],
      "variants": ["standardni"] },
    { "key": "koncetina", "allowed_entities": ["prsty", "kopyta",
      "drapy", "paraty", "dlan", "chodidlo", "tlapa"],
      "variants": ["ruka", "noha", "predni_noha", "zadni_noha",
      "tlapa", "kopytova_noha"] },
    { "key": "ocas", "allowed_entities": ["zihadlo", "kyj"],
      "variants": ["kratky", "dlouhy", "chapavy"] },
    { "key": "kridlo", "allowed_entities": ["letky", "blana"],
      "variants": ["pernate", "blanite_netopyri", "hmyzi"] },
    { "key": "ploutev", "allowed_entities": ["paprsky", "trny"],
      "variants": ["prsni", "brisni", "hrbetni", "ritni", "ocasni"] },
    { "key": "chapadlo", "allowed_entities": ["prisavky"],
      "variants": ["uchopove", "zahave", "krmne", "pohybove"] }
  ],
  "entity_types": ["oci", "usi", "nos", "usta", "zuby", "zobak",
    "rohy", "parohy", "vibrisy", "povrch_tela", "prsty", "kopyta",
    "drapy", "paraty", "dlan", "chodidlo", "tlapa", "zihadlo",
    "kyj", "letky", "blana", "paprsky", "trny", "prisavky"],
  "functions": ["pohyb", "uchop", "utok", "smysl", "obrana"],
  "grip_types": ["plny", "castecny", "zobak", "chapadlo",
    "chobot", "zadny"],
  "defense_codes": ["kuze", "srst", "krunyr", "zadna"]
}
```

Výčet entit a variant je NÁVRH uzavřeného slovníku pro N1: jen to,
co potřebuje migrace 5 profilů a tvar podle sekcí 2.9 a 2.10.
Nová entita nebo varianta se přidá daty modelu a novou verzí
modelu, bez změny kódu adaptéru. Chobot ve slovníku N1 není,
čeká na A9. Varianty entit (například `predni` a `bocni` u očí)
jsou volitelné pole entity. Podle rozhodnutí D4 má každá entita
ve slovníku modelu uzavřený seznam povolených variant a neznámá
varianta entity je chyba validace, stejně jako neznámá varianta
objektu. Slovník proto u každé entity nese její varianty, i když
se parametry orgánů zadávají až v dalším kroku. Příklad JSON
výše seznamy variant entit zkracuje; v bloku N1.1 dostane každá
entita ve slovníku vlastní uzavřený seznam variant a entita bez
variant má seznam prázdný, takže u ní žádná varianta neprojde.

### 2.2 Profil v katalogu

```json
"anatomy": {
  "grip_type": "castecny",
  "grip_capable_part_count": 1,
  "objects": [
    { "group": "trup", "variant": "standardni", "count": 1,
      "functions": ["obrana"], "is_vital": true,
      "defense_code": "srst", "entities": [],
      "evidence_status": "estimated", "source": "..." },
    { "group": "hlava", "variant": "standardni", "count": 1,
      "functions": ["smysl"], "is_vital": true,
      "defense_code": "srst",
      "entities": [
        { "type": "oci", "count_per_object": 2,
          "functions": ["smysl"], "defense_code": "srst",
          "evidence_status": "estimated", "source": "..." },
        { "type": "usi", "count_per_object": 2,
          "functions": ["smysl"], "defense_code": "srst",
          "evidence_status": "estimated", "source": "..." },
        { "type": "usta", "count_per_object": 1,
          "functions": ["uchop", "utok"], "defense_code": "srst",
          "evidence_status": "estimated", "source": "..." }
      ],
      "evidence_status": "estimated", "source": "..." },
    { "group": "koncetina", "variant": "noha", "count": 4,
      "functions": ["pohyb", "utok"], "is_vital": false,
      "defense_code": "srst", "entities": [],
      "evidence_status": "estimated", "source": "..." },
    { "group": "ocas", "variant": "dlouhy", "count": 1,
      "functions": [], "is_vital": false,
      "defense_code": "srst", "entities": [],
      "evidence_status": "estimated", "source": "..." }
  ],
  "evidence_status": "estimated", "source": "..."
}
```

Pravidla tvaru:

- Objekt: `group` ze slovníku, `variant` ze seznamu variant
  skupiny, `count` je počet instancí objektu (celé tělo), funkce,
  vitalita, kód obrany, entity, provenience. Dva záznamy téže
  skupiny se liší variantou (člověk `koncetina/ruka` 2 a
  `koncetina/noha` 2); duplicita skupiny a varianty je chyba
  validace.
- Entita: `type` musí být v `allowed_entities` skupiny,
  `count_per_object` je počet na jeden objekt, funkce, kód obrany,
  provenience. Volitelná pole pro další kroky: `variant`,
  `abilities` (seznam klíčů schopností) a `parameters` (mapa
  katalogových parametrů `snake_case`); schopnosti a parametry se
  v N1 nezadávají a validace u nich hlídá jen tvar klíčů. Varianta
  entity se naproti tomu podle D4 validuje proti uzavřenému
  seznamu variant dané entity ve slovníku modelu a neznámá
  varianta je chyba. Tím se tvar nebude muset migrovat znovu při
  parametrech orgánů.
- Volitelná postavení objektu: `side`, `pair_index`, `order`,
  `orientation_deg` (stabilní natočení vůči trupu, osa hlavy
  podle sekce 2.10). V N1 se v profilech nezadávají; pole existují,
  aby hydra a ztráta oka nemusely čekat na další migraci tvaru.
- Celkový počet entity je `count` objektu krát
  `count_per_object`, s nasycením na `int.MaxValue` jako dnešní
  součty, aby extrémní data nepřetekla. Hydra se 3 hlavami
  a `oci` 2 na hlavu má 6 očí dopočtem.
- Chybějící entita znamená neaplikovatelnou schopnost, ne nulu
  jako naměřenou hodnotu. Objekt s `count` 0 je chyba validace;
  neaplikovatelný objekt se vynechá.
- Provenience zůstává na profilu, objektu i entitě a do otisku
  nevstupuje, stejně jako dnes.

### 2.3 Mapovací tabulka staré na nové

| Starý klíč a úroveň | Nový klíč a úroveň | Migrace |
| --- | --- | --- |
| `hlava`, typ části | `hlava`, skupina objektu | zůstává, entity uvnitř se doplní z `oko/ucho/usta/roh` |
| chybí | `trup`, skupina objektu | přibývá do všech 5 profilů, vitální, obrana podle druhu jako pracovní hodnota |
| `ruka`, typ části | `koncetina`, varianta `ruka` | sloučení do skupiny, funkce a počet beze změny |
| `noha`, typ části | `koncetina`, varianta `noha` | sloučení do skupiny, funkce a počet beze změny |
| `ocas`, `kridlo`, `ploutev`, `chapadlo` | tytéž skupiny objektů | zůstávají |
| `oko`, typ části | `oci`, entita uvnitř `hlava` | přesun na entitu, počet na jednu hlavu |
| `ucho`, typ části | `usi`, entita uvnitř `hlava` | přesun na entitu, počet na jednu hlavu |
| `usta`, typ části | `usta`, entita uvnitř `hlava` | přesun na entitu, funkce včetně `uchop` u vlka |
| `drap`, typ části | `drapy`, entita uvnitř `koncetina` | přesun na entitu; žádný z 5 profilů `drap` dnes nemá (o) |
| `roh`, typ části | `rohy`, entita uvnitř `hlava` | přesun na entitu; u jelena oprava dat na `parohy` |
| funkce, typy úchopu, kódy obrany | beze změny | slovník zůstává, vazby na potřeby a pohybové efektory jsou další krok |

### 2.4 Migrace 5 profilů

Funkce, počty, obrana a provenience se přebírají beze změny;
jediné věcné změny dat jsou přidaný `trup` a jelení `parohy`.
Obrana trupu je podle rozhodnutí D5 pracovní hodnota podle
druhu označená k doladění: člověk
a lidský strop `kuze`, vlk, jelen a zajíc `srst`, funkce
`obrana`, vitální ano. Tím mají všechny profily vitální objekty
2 místo 1.

| Profil | Objekty po migraci | Entity na objekt | Kontrola |
| --- | --- | --- | --- |
| `clovek`, `clovek_lidsky_strop` | `trup` 1, `hlava` 1, `koncetina/ruka` 2, `koncetina/noha` 2 | hlava: `oci` 2, `usi` 2, `usta` 1 | úchop `plny` 2, volné části 2 |
| `vlk_obecny` | `trup` 1, `hlava` 1, `koncetina/noha` 4, `ocas` 1 | hlava: `oci` 2, `usi` 2, `usta` 1 s `uchop` | úchop `castecny` 1, volné části 1 přes ústa |
| `jelen_evropsky` | `trup` 1, `hlava` 1, `koncetina/noha` 4, `ocas` 1 | hlava: `oci` 2, `usi` 2, `usta` 1, `parohy` 2 | úchop `zadny` 0, volné části 0, parohy obrana `zadna` |
| `zajic_polni` | `trup` 1, `hlava` 1, `koncetina/noha` 4, `ocas` 1 | hlava: `oci` 2, `usi` 2, `usta` 1 | úchop `zadny` 0, volné části 0 |

Varianta ocasu (`dlouhy` proti `kratky`) je podle rozhodnutí D5
pracovní hodnota označená k doladění; dnešní data variantu
nemají a migrace ji nesmí vymyslet potichu. Parohy jen u samce a sezónně se v N1 nekódují,
profil je šablona druhu; odchylka pohlaví a sezóny je další krok
a v plánu se to výslovně poznamená u profilu jelena.

### 2.5 Dopočty nad vnořeným tvarem

Jediné místo vzorců zůstává jádro ECSS (`EcssAnatomy`), adaptér
a přehled je jen přebírají:

- nositelé funkce: objekty s funkcí (počet instancí) plus entity
  s funkcí (celkový počet přes objekty). Úchopový nositel je
  objekt nebo entita s funkcí `uchop`; u vlka jsou to `usta`
  uvnitř hlavy, u člověka `koncetina/ruka`.
- `GripPartCount`: součet nositelů `uchop`. Deklarovaný počet
  úchopových částí smí být nejvýš tento součet (R2-27).
- `FreePartCount`: minimum z deklarovaného počtu a součtu
  nositelů `uchop` bez funkce `pohyb` na témže nositeli.
  Entita `usta` funkci `pohyb` nemá, i když hlava jako objekt
  pohyb nemá také; končetina s `uchop` a `pohyb` se do volných
  částí nepočítá. Výsledky 5 profilů musí zůstat 2, 2, 1, 0, 0.
- celkové počty entit, vitálních objektů a objektů podle skupiny
  pro validátor, přehled a diagram.
- ztráta objektu jako dopočet nad šablonou: odebrání objektu
  odebere jeho entity; v N1 se to ověří jen testovací fixture
  hydry, runtime stav jedince N1 neřeší.

## 3. Herní plochý export

Katalog drží vnořenou strukturu, hra dostane plochý balíček podle
potřeby. Dnešní herní tvar `SpeciesAnatomyPart(Type, Count,
Functions, IsVital, DefenseCode)` variantu ani úroveň nenese:
ploché řádky `koncetina` 4 u člověka by ztratily rozdíl ruka/noha
a úchop, řádky objektů a entit vedle sebe by se nesměly sčítat.
Proto je tvar herního exportu rozhodnutí D1, ale podle Janova
rozhodnutí 2026-12-16 až před herní fází N1.5 a N1.6, ne před
implementací katalogové části. Návrh níže zůstává návrh.

NÁVRH D1: ploché řádky s úrovní a variantou, nový veřejný typ
`SpeciesAnatomyRow(Group, Variant, Entity, Count, Functions,
IsVital, DefenseCode)` místo `SpeciesAnatomyPart`; `Entity` je
prázdné u řádku objektu, `Count` je celkový počet v těle.
`SpeciesAnatomyProfile` nese `GripType`, `GripCapablePartCount`
a řádky. Počet veřejných typů zůstane 122 (jeden typ nahrazen
jedním), ale je to změna veřejného API a zapíše se do
`organismus/ZASADY_API.md`. Žádný modul profil nečte, takže
chování, hashe ani goldeny se změnit nesmí.

Alternativy D1: ponechat `SpeciesAnatomyPart` a exportovat staré
klíče (migrace se do hry nedostane, trup a parohy chybí); vnořené
veřejné typy v Organismu (povrch roste, hra strukturu zatím
nepotřebuje); profil z herního balíčku vypustit do prvního modulu,
který ho čte (povrch klesne o 2 typy, F2.7 se ruší). Doporučení je
řádkový export podle návrhu, protože drží plochý balíček a přitom
neztrácí variantu ani entitu.

Export je deterministický: pořadí řádků podle pořadí objektů
a entit v katalogu, funkce v pořadí zadání, žádná provenience
v herním balíčku. Nové herní parametry i při převodu 1:1 podle
pravidla datového modelu; řádek není alias katalogového objektu.

## 4. Kroky migrace po blocích

Pořadí bloků podle Janova rozhodnutí 2026-12-16: katalogová část
N1.0, N1.1, N1.2, N1.3, N1.4 a diagram N1.7 první, potom herní
fáze N1.5 a N1.6 jako poslední v rámci N1, závěr N1.8. Číslování
bloků se nemění, mění se jen pořadí provedení N1.7 před N1.5.

Každý blok je malý commit na vlastní větvi `ecss-n1-anatomie`
z `ecss-konsolidace` podle rozhodnutí D2, po každém
bloku nezávislé skeptické review a nálezy opravené nebo ohlášené před
dalším blokem (pravidlo Jana z 2026-12-15). Kód a data se mění
spolu v blocích, které je potřebují; mezistav, kdy katalog nejde
načíst, nesmí zůstat na konci bloku. Push a merge jen na Janovo
slovo.

### Blok N1.0: základna před migrací

- Zapsat výchozí čísla: verze modelu, katalogu a adaptéru, otisk
  vstupů a základu, počty testů ECSS a Organismu, volné části
  5 profilů, vitální části, výstup diagramu anatomie.
- Test ekvivalence jako příprava: celkové počty podle starých
  typů pro 5 profilů, aby blok N1.3 porovnal nové celky proti nim
  s jedinou povolenou odchylkou `trup` a `parohy`.
- Skeptické review: základna je reprodukovatelná z čistého stromu.

### Blok N1.1: slovník a verze modelu

- `ecss/model/model.json`: slovník podle sekce 2.1 včetně
  uzavřených seznamů variant entit podle D4 a nová verze modelu
  zvýšená o jednu řadu podle D3 (NÁVRH názvu `ecss-model-2b-1`),
  stará verze se odmítne. Katalogová data
  profilů se v tomto bloku ještě nemění; načítání nového slovníku
  musí zvládnout blok N1.2, proto N1.1 a N1.2 mohou být jeden
  commit, když by mezistav nešel ověřit testy.
- Skeptické review: slovník neobsahuje entity ani varianty bez
  použití nebo bez zdroje v sekcích 2.9 a 2.10, každá entita má
  uzavřený seznam variant podle D4; chobot chybí vědomě.

### Blok N1.2: jádro ECSS, typy a načítání

- `Anatomy.cs`: `AnatomyDefinition` se skupinami, povolenými
  entitami a variantami; nové typy objektu a entity místo
  `AnatomyPart`; `EcssAnatomy` dopočty podle sekce 2.5 včetně
  nasycených součtů a součinů.
- `EcssJson.cs`: přísné načítání nového tvaru, neznámá pole jsou
  chyba jako dnes. Starý plochý tvar JSON anatomie se po migraci
  odmítne chybou podle rozhodnutí D6, bez duálního parseru;
  katalog je jen v repu a verze modelu tvar určuje. Stará verze
  modelu a katalogu se podle D3 rovněž odmítne.
- Testy tvaru: hydra fixture 3 hlavy, `oci` celkem 6; ztráta
  hlavy v dopočtu; přetečení počtů; neznámá skupina, entita
  v nepovolené skupině, neznámá varianta objektu i entity podle
  D4, duplicita skupiny a varianty, starý plochý tvar a stará
  verze podle D6 a D3.
- Skeptické review: žádný druhý zdroj pravdy vzorce volných částí,
  klíče jen tvarová kontrola v kódu a věcná ve validátoru.

### Blok N1.3: katalog 5 profilů

- Přepsat anatomii 5 katalogových JSON podle sekce 2.4, nová
  verze katalogu zvýšená o jednu řadu podle D3 (NÁVRH názvu
  `ecss-katalog-2b-1`), stará verze se odmítne, provenience
  pravdivě pracovní odhad a u trupu a parohů poznámka migrace N1.
- Test ekvivalence z N1.0: celky sedí, odchylky jen `trup`
  a jelení `parohy`; volné části 2, 2, 1, 0, 0; vitální objekty
  všude 2.
- Skeptické review: žádná hodnota se při přepisu nezměnila potichu,
  varianta ocasu a obrana trupu jsou označené pracovní.

### Blok N1.4: validátor a lapsy

- Kontroly slovníku: skupiny, povolené entity, uzavřené seznamy
  variant objektů i entit podle D4, funkce, úchopy, obrany,
  duplicity, tvar klíčů. Neznámá varianta je chyba validace.
- Kontroly profilu: entita jen v povolené skupině, počty kladné,
  deklarovaný úchop proti novému `GripPartCount`, úchop bez
  nositele. Profil bez trupu je podle rozhodnutí D7 chyba
  validace; výjimkou je jen organismus bez trupu výslovně
  označený v katalogu, konkrétní pole označení se zavede v tomto
  bloku jako součást tvaru profilu a bez označení chyba platí
  vždy. Tím se pro trup zpřísňuje dnešní varování podle R2-16b.
- Lapsy přesunout ze starých typů na entity a objekty: párovost
  entit `oci/usi` na hlavu a objektů `koncetina/kridlo/ploutev`
  podle varianty, dosah zraku bez `oci`, sluch bez `usi`,
  křídla proti hmotnosti přes skupinu `kridlo`, pohyb bez
  nositele `pohyb`. Staré lapsy hlava proti ústům zanikají
  tvarem dat a nahradí je kontrola povolené entity.
- Skeptické review: každý dnešní laps má nový ekvivalent, nebo
  je v plánu výslovně zrušený tvarem dat; žádný laps se neztratí
  potichu.

Poznámka k přeložitelnosti katalogové části: adaptér dnes čte
plochý profil přímo, takže po N1.2 a N1.3 se bez minimálního
vnitřního převodu vnořeného profilu na dosavadní plochý tvar
nepřeloží. Takový převod v katalogových blocích je jen pojistka
přeložitelnosti buildu, není to herní export ani rozhodnutí D1;
konečný tvar exportu, otisky a regenerace presetů se dělají až
v herní fázi N1.5 a N1.6, otisk se tak regeneruje jednou, na
konci migrace.

### Blok N1.5: adaptér, preset a otisky (herní fáze, poslední v rámci N1)

- `PresetGenerator.cs`: generovaný preset nese ploché řádky podle
  D1, přehled škál počítá volné části z jádra ECSS a ukazuje
  objekty a entity místo starých částí.
- `EcssFingerprint.cs`: kanonický zápis slovníku a vnořeného
  profilu včetně variant, entit a počtů na objekt; provenience
  mimo otisk jako dnes. Zvýšit `AdapterVersion` (NÁVRH
  `ecss-adapter-willage-2b-4`, D3).
- Regenerovat generované presety a přehled; regenerace podruhé
  beze změny (idempotence), srovnávací test F2.3 dál jen hlásí
  rozdíly, nepřepíná hodnoty.
- Skeptické review: otisk se změnil jen migrací, změna pořadí
  v JSON bez věcné změny otisk nemění tam, kde to dnešní otisk
  také nedělá.

### Blok N1.6: Organismus, herní tvar a veřejný povrch (herní fáze)

- `SpeciesAnatomyProfile` a řádkový typ podle D1, syntaktická
  kontrola klíčů přes `ModuleGraph.IsValidId` jako dnes, počty
  nezáporné, funkce bez duplicit.
- `organismus/ZASADY_API.md`: zápis změny povrchu, počet typů
  po migraci, důvod a rozhodnutí D1.
- Testy Organismu: konstrukce profilu, odmítnutí neplatných
  klíčů a záporných počtů, generovaný preset jde načíst,
  existující hashe a goldeny beze změny.
- Skeptické review: žádný modul profil nečte, veřejný povrch
  roste jen podle D1, žádné nové české názvy typů.

### Blok N1.7: diagram a dokumentace (katalogová část, před herní fází)

- `ecss/diagramy/generuj_anatomii.py` na vnořený tvar: objekty,
  entity, celkové počty, volné části, vitální objekty, lapsy;
  regenerovat `anatomie.mmd`, `anatomie.png` a tabulku v README
  diagramů. Ručně se výstupy neupravují.
- Poznámky o provedení katalogové části N1 do datového modelu
  sekce 2.11,
  konceptu ECSS a plánu řezu 2; původní texty rozhodnutí se
  nepřepisují, doplní se stav.
- Skeptické review: diagram sedí s katalogem, kontrola shody
  diagramů prochází, dokumentace netvrdí kalibraci tam, kde je
  pracovní odhad.

### Blok N1.8: celek a audit

- Celé testy ECSS, Organismu a generátoru GEO, pokud se ho změna
  dotkne; diagramová kontrola; idempotentní regenerace presetů
  i diagramu.
- Nezávislý skeptický audit celé migrace proti tomuto plánu:
  ekvivalence dat, volné části vlka a člověka, jelení parohy,
  trup ve všech profilech, otisky, povrch API, goldeny.
- Zpráva Janovi s odkazem na poslední commit; merge na main
  až na jeho slovo.

## 5. Dopady a rizika

| Dopad | Co se stane | Ochrana |
| --- | --- | --- |
| Otisk vstupů a základu | záměrně se změní slovníkem, profilem, trupem a parohy | základna N1.0, změna se hlásí jako migrace, ne jako chyba |
| Generované presety a přehled | regenerace, hlavička nese nové verze a otisk | idempotence, srovnávací test jen hlásí |
| Goldeny a hashe Organismu | nesmí se změnit, profil žádný modul nečte | test v N1.6 a N1.8, změna je stop |
| Veřejný povrch Organismu | podle D1 náhrada typu, růst, nebo pokles o 2 typy | rozhodnutí D1 před herní fází N1.5 a N1.6, zápis v ZASADY_API |
| Volné části vlka | riziko pádu 1 na 0, když dopočet mine entitu `usta` | dopočet přes nositele včetně entit, test ekvivalence |
| Volné části člověka | riziko záměny variant `ruka` a `noha` v plochém exportu | varianta v řádku exportu podle D1 |
| Jelení parohy | věcná oprava dat, ne přejmenování; pohlaví a sezóna nekódované | poznámka v provenienci a plánu |
| Trup | vitální objekty 1 na 2, počty a diagram se změní, obrana pracovní | pracovní hodnota označená, rozhodnutí D5 |
| Validátor | staré typy natvrdo, lapsy se musí přesunout bez ztráty | seznam ekvivalentů v N1.4 |
| Starý tvar JSON | po migraci se odmítne, externí kopie katalogu by nešly načíst | rozhodnutí D6, verze modelu tvar určuje |
| Rozsah | tvar svádí přidat parametry orgánů a schopnosti rovnou | volitelná pole ano, hodnoty až další krok |

## 6. Kritéria hotovosti

- Katalog, model a adaptér mají nové verze a načtou se bez chyb
  validace; varování lapsů jsou jen ta, která existovala před
  migrací, nebo jsou výslovně ohlášená.
- Ekvivalence 5 profilů proti základně N1.0 s jedinou věcnou
  odchylkou `trup` a jelení `parohy`; volné části 2, 2, 1, 0, 0;
  vitální objekty 2 u každého profilu.
- Hydra fixture: 3 hlavy, `oci` 2 na hlavu, celkem 6; odebrání
  hlavy v dopočtu odebere její entity.
- Neznámá varianta entity i objektu, starý plochý tvar JSON,
  stará verze modelu a katalogu a profil bez trupu bez označení
  organismu bez trupu jsou chyby podle D3, D4, D6 a D7.
- Generované presety a diagram regenerované a idempotentní;
  otisky ohlášené jako změněné migrací.
- Testy ECSS a Organismu procházejí, hashe a goldeny Organismu
  beze změny, veřejný povrch odpovídá rozhodnutí D1 a zápisu
  v ZASADY_API.
- Skeptické review po každém bloku a závěrečný audit hotové,
  nálezy opravené nebo ohlášené Janovi.

## 7. Pořadí a závislosti

Pořadí podle Janova rozhodnutí 2026-12-16, herní fáze poslední
v rámci N1: N1.0 základna, N1.1 a N1.2 slovník a jádro, N1.3
katalog, N1.4 validátor a N1.7 diagram a dokumentace jako
katalogová část první, potom herní fáze N1.5 adaptér a otisky
a N1.6 Organismus, závěr N1.8 celek a audit. N1.5 a N1.6 závisejí
na rozhodnutí D1 a D1 se rozhodne až před herní fází. Rozhodnutí
D2 až D7 pro katalogovou část jsou schválená a zapsaná v sekci 8.
Další oblasti datového modelu se definují katalogově a jejich
herní export se řeší až v závěrečné herní fázi celého modelu.

## 8. Rozhodnutí

D1 Jan schválil 2026-12-16 před herní fází. D2 až D7 Jan schválil
2026-12-16 pro katalogovou část.

| ID | Rozhodnutí Jana 2026-12-16 |
| --- | --- |
| D1 | Řádky `SpeciesAnatomyRow` s vazbou na nadřazený objekt místo `SpeciesAnatomyPart`: index nadřazeného řádku, počet entity na jeden objekt, plochý balíček, povrch 122 typů, struktura zpětně složitelná. Herní fáze je poslední v rámci N1. |
| D2 | Vlastní větev `ecss-n1-anatomie` z `ecss-konsolidace`, malé commity po blocích, merge zpět i na main jen na Janovo slovo. |
| D3 | Verze modelu a katalogu se zvýší o jednu řadu a stará verze se odmítne. NÁVRH názvů `ecss-model-2b-1` a `ecss-katalog-2b-1`; verze adaptéru se zvýší v herní fázi N1.5. |
| D4 | Uzavřený slovník variant entit v modelu už v N1. Neznámá varianta entity i objektu je chyba validace. |
| D5 | Pracovní hodnoty trupu a ocasu označené k doladění. Trup je vitální s obranou podle druhu a funkcí `obrana`; ocas `dlouhy` u vlka a jelena, `kratky` u zajíce. |
| D6 | Starý plochý tvar JSON anatomie se po migraci odmítne chybou, bez duálního parseru. |
| D7 | Profil bez trupu je chyba validace. Výjimkou je jen organismus bez trupu výslovně označený v katalogu. |

Herní fáze N1.5 a N1.6 podle D1 i závěr N1.8 jsou hotové,
viz sekce 11 a 12. Merge zpět i na main jen na Janovo slovo.

## 9. Základna N1.0 před migrací

Zapsáno při implementaci katalogové části na větvi
`ecss-n1-anatomie` z `ecss-konsolidace` (985de1c), ověřeno během
testů na čistém stromu před změnou dat:

- verze: model `ecss-model-2a-2`, katalog `ecss-katalog-2a-2`,
  adaptér `ecss-adapter-willage-2b-3`;
- otisk vstupů uložených generovaných výstupů
  `42d2f8b398b693d275666d076e645bb22b0bee0c517157112bf7ac23a9b63209`;
- testy ECSS OK 191 před základnou, OK 194 se základnou N1.0;
  testy Organismu OK 2119;
- volné části 5 profilů 2, 2, 1, 0, 0 (člověk, lidský strop,
  vlk, jelen, zajíc), vitální část v každém profilu 1, hlava;
- celkové počty starých typů hlídá test ekvivalence v sekci
  Migrace N1 základna v `cs/Willage.Ecss.Tests/Program.cs`;
  po migraci se porovnají proti objektům a entitám s jedinou
  povolenou odchylkou `trup` a jelení `parohy`.

Skeptické review N1.0: základna je reprodukovatelná z čistého
stromu, regenerace diagramu i generovaných výstupů je před
migrací idempotentní a pracovní strom po bězích zůstal čistý
kromě záměrné změny testů základny.

## 10. Stav katalogové části

Implementováno 2026-12-16 na větvi `ecss-n1-anatomie`
z `ecss-konsolidace` na Janův pokyn pokračuj, malé commity
po blocích, bez pushe a bez merge:

- N1.0 základna a test ekvivalence, sekce 9;
- N1.1 až N1.3 v jednom commitu, protože mezistav s novým
  slovníkem a starým katalogem by nešel načíst: slovník skupin,
  entit a uzavřených variant, model `ecss-model-2b-1`, jádro
  a načítání vnořeného tvaru, katalog 5 profilů
  `ecss-katalog-2b-1` s trupem a jeleními parohy, adaptér jen
  minimální vnitřní převod na dosavadní plochý tvar;
- N1.4 validátor a lapsy na entity a objekty, profil bez trupu
  chyba podle D7;
- N1.7 diagram a dokumentace, generátor na vnořený tvar,
  `anatomie.mmd`, `anatomie.png` a tabulka regenerované.

Ekvivalence: celky 5 profilů sedí se základnou N1.0, jediné
věcné odchylky trup a parohy, volné části 2, 2, 1, 0, 0,
vitální objekty 2. Tělo generovaných presetů a přehledu přes
vnitřní převod je bajtově stejné jako před migrací, liší se jen
hlavička s verzemi a otiskem. Uložené generované výstupy se
v katalogové části neregenerují, otisk a presety se regenerují
až v herní fázi N1.5, proto dvě kontroly regenerace v testech
ECSS do herní fáze hlásí rozdíl uložených výstupů.

Zbývá herní fáze: N1.5 adaptér, kanonický otisk vnořeného tvaru
a regenerace presetů a přehledu, N1.6 Organismus a veřejný
povrch podle schváleného D1, N1.8 celek a audit. Merge zpět
i na main jen na Janovo slovo.

## 11. Stav herní fáze

Implementováno 2026-12-16 na větvi `ecss-n1-anatomie` podle
rozhodnutí D1 Jana, bez pushe a bez merge:

- D1 zapsané do sekcí 3 a 8: řádky `SpeciesAnatomyRow` s indexem
  nadřazeného řádku a počtem entity na jeden objekt, plochý
  balíček, povrch 122 typů, struktura zpětně složitelná. Řádek
  entity nese i vlastní variantu entity, jinak by se v exportu
  ztratila; profil nese příznak organismu bez trupu.
- N1.5 a N1.6 v jednom commitu, protože mezistav s novým tvarem
  generovaného presetu a starým veřejným typem Organismu by nešel
  přeložit: adaptér exportuje řádky v pořadí objektů a entit
  katalogu, přehled škál ukazuje objekty a entity místo starých
  částí, kanonický otisk vnořeného slovníku i profilu včetně
  variant, postavení, schopností a parametrů entit, formát otisku
  `ecss-otisk-5`, adaptér `ecss-adapter-willage-2b-4`, presety
  a přehled regenerované a idempotentní.
- Organismus: `SpeciesAnatomyRow` místo `SpeciesAnatomyPart`,
  profil validuje vazby řádků na dřívější řádek objektu téže
  skupiny a varianty, zápis povrchu v `organismus/ZASADY_API.md`,
  počet veřejných typů ověřený reflexí 122, žádný modul profil
  nečte, hashe a goldeny beze změny.
- Testy: ECSS OK 198, záměrné chyby regenerace z katalogové části
  zmizely; Organismus OK 2120; Gen OK 754; kontrola shody
  diagramů OK.
  Otisk vstupů po migraci
  `88f718841635786764cad1bcabf024349f5d7691f8504d024394e20a173b2262`.

Závěr N1.8 celek a audit je hotový, viz sekce 12. Merge zpět
i na main jen na Janovo slovo.

## 12. Stav závěru N1.8: celek a audit

Hotovo 2026-12-16 na větvi `ecss-n1-anatomie` na Janův pokyn
pokračuj, bez pushe a bez merge:

- Celé testy na finálním stromu: ECSS OK 199, Organismus
  OK 2120, Gen OK 754, všechny chyb 0. Kontrola shody diagramů
  OK. Regenerace presetů a přehledu dvakrát po sobě beze změny,
  otisk vstupů
  `88f718841635786764cad1bcabf024349f5d7691f8504d024394e20a173b2262`;
  regenerace diagramu anatomie dvakrát po sobě beze změny
  pracovního stromu.
- Nezávislý skeptický audit celé migrace proti tomuto plánu
  a rozhodnutím D1 až D7 ověřil ekvivalenci 5 profilů s jedinými
  věcnými odchylkami trup a jelení parohy, volné části 2, 2, 1,
  0, 0, vitální objekty 2, hydra fixture, odmítnutí neznámých
  variant, starého tvaru a starých verzí, profil bez trupu podle
  D7, řádky D1 s vazbou na nadřazený objekt, otisk vnořeného
  tvaru, povrch 122 typů, žádný modul profil nečte a hashe
  a goldeny Organismu nedotčené.
- Blokující nález auditu opravený v N1.8: herní export tiše
  zahazoval volitelná pole postavení objektu a schopností
  a parametrů entity, která řádek zatím nenese. Export je nyní
  při jejich zadání hlasitě odmítne a hlídá to test; rozšíření
  řádku přijde s prvním modulem, který tato pole čte. Zastaralé
  poznámky o zbývající herní fázi v datovém modelu, konceptu,
  plánu řezu 2 a README ECSS srovnané se stavem.
- Neblokující nálezy auditu ohlášené, neopravované v N1.8:
  test ekvivalence hlídá celkové počty, ne funkce, obranu
  a vitalitu jednotlivých objektů; testy otisku nehlídají všechna
  pole, která otisk nese; povrch 122 typů nemá automatický test;
  herní profil přijme duplicitní řádky a deklarovaný úchop nad
  nositele, katalogová validace to odmítá; odmítá se jen přesná
  předchozí verze; diagram anatomie má druhou kopii vzorců
  v Pythonu s odchylkami od validátoru, na současném katalogu
  se výsledky shodují.
- Verdikt: migrace N1 je připravená k merge. Merge zpět na
  `ecss-konsolidace` i na main jen na Janovo slovo.
