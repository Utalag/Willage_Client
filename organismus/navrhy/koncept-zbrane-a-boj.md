# Koncept: zbraně a boj v Organismu

Stav: koncepční návrh, ne implementace a ne rozhodnutá specifikace.
Produktová rozhodnutí jsou Janova, návrhy k rozhodnutí jsou číslované
ZBR-01 až ZBR-06 na konci.

Východisko od Jana (2026-12-15): do Organismu bude potřeba přidat boj
a s tím spojené zbraně. Je pár základních skupin zbraní, vrozené
a nástroje. Vrozené jsou drápy a zuby, nástroj je nůž a podobně.
Navzájem se to nevylučuje. Musíme definovat a mít možnost určit, co
smí zbraň jako nástroj používat.

Ucelený koncepční rámec je v `ecss/KONCEPT_ECSS.md` sekce 8, tenhle
dokument drží podrobnosti a návrhy ZBR-01 až ZBR-06.

Navazuje na:

- M11 boj (`organismus/M11_boj/M11_boj.md`): dnes počítá s nastavenou
  zbraní nebo přirozenou zbraní druhu, klíč `combat_weapon` nese id
  zbraně nebo přirozené zbraně a vzorce útočného a obranného čísla
  berou zbraň jako vstup. Co zbraň je a kdo ji smí používat, M11
  zatím nedefinuje.
- Plán řezu 6 M06: zástupný boj je doporučující, ne závazný,
  implementace odložená. Zástupné části Z1 až Z10 mají náhradní body,
  skutečný boj potřebuje M11 boj a M12 zdraví. Tento koncept je jeden
  z navazujících bodů, ze kterých se řez 6 před implementací sladí
  s tehdejším kódem.
- ECSS: anatomický profil a rozsahy druhu jsou návrh pro 1C
  (E1-23 až E1-27 v `ecss/PLAN_ECSS_REZ1.md`), zatím laděné
  v prototypu v Google Tabulkách. Vrozené zbraně a úchop se odvozují
  z částí těla, zranitelnosti a bojový duch jsou katalogová data
  druhu.
- Starý návrh HeroesOfLegends_V2: části těla nesou útok a obranu,
  přirozená zbraň rasy a zranitelnosti jako násobky. Odtud tvar
  anatomie, ne čísla ani DrD škály.

## 1. Dvě základní skupiny zbraní

### 1.1 Vrozené zbraně

Součást těla tvora, odvozené z anatomického profilu druhu, ne
předmět. Příklady: drápy, zuby a čelisti, zobák, rohy a parohy,
kopyta, ocas, jedové žlázy a žihadlo, chapadla, krunýř jako obrana.

- Každá vrozená zbraň je vázaná na část těla z anatomie: typ části,
  počet a funkce. Ztráta nebo zranění části těla zbraň omezuje nebo
  ruší, což je vstup pro M12 zdraví.
- Parametry druhu: typ poškození, dosah, rychlost útoku a síla
  odvozená z vlastností ECSS, ne ruční číslo. Síla skusu není
  metrika Síly v ECSS (E1-04), jako parametr vrozené zbraně ale
  existovat může, protože tam patří mechanicky, ne do souhrnné síly.
- Tvor je má vždy, nedají se odložit, ztratit ani předat. V boji
  jsou výchozí zbraň, když tvor žádný nástroj nedrží.

### 1.2 Zbraně jako nástroje

Předměty mimo tělo tvora: nůž, meč, kopí, sekera, luk a šípy, prak,
hůl, štít jako obranný nástroj. Patří do inventáře M17 a světa,
ne do anatomie.

- Parametry předmětu: typ úchopu, hmotnost, délka a dosah, typ
  poškození, požadovaná síla a obratnost, náročnost na dovednost.
- Dají se vyrobit, najít, ztratit, zlomit a předat. Bez předmětu
  v inventáři a v dosahu části těla, která ho drží, zbraň neexistuje.
- Výroba a kulturní předávání patří k učení a znalostem, ne k druhu.

### 1.3 Nevylučují se

Tvor může mít vrozené zbraně a zároveň používat nástroj. Člověk
s nožem má pořád zuby a pěsti, vlk nástroj nepoužije, ale jeho
zuby a drápy jsou plnohodnotná zbraň. V boji se volí, čím tvor
útočí: nástroj, když ho drží a umí ho použít, jinak vrozená zbraň.
Odložení, ztráta nebo zlomení nástroje vrací tvora na vrozené
zbraně, ne do bezbrannosti. Obrana obdobně: krunýř, kůže a srst
jako vrozená obrana vedle štítu a zbroje jako nástrojů.

## 2. Co smí zbraň jako nástroj používat

Použitelnost nástroje se určuje ze tří stran. Všechny tři musí
sedět, jinak tvor nástroj drží nanejvýš jako předmět, ne jako zbraň.

### 2.1 Předpoklady tvora z anatomie

- Úchop: část těla schopná nástroj držet a ovládat. Ruka
  s protistojným palcem je plný úchop, tlapa s drápy částečný,
  zobák, chapadlo a chobot vlastní typy úchopu, kopyto a ploutev
  úchop nemají. Typy úchopu jsou data anatomického profilu druhu,
  ne seznam druhů v kódu.
- Počet volných částí: jednoruční nástroj jednu, luk a obouruční
  zbraň dvě, štít druhou ruku. Část těla obsazená pohybem, například
  křídlo v letu, nástroj zároveň držet nemůže.
- Velikost a síla: hmotnost a délka nástroje proti hmotnosti,
  velikostní třídě a Síle tvora z ECSS. Nástroj nad možnosti tvora
  se nedá ovládat, i když ho tvor unese.

### 2.2 Předpoklady tvora ze schopností

- Inteligence: dílčí parametr používání nástrojů a řešení problémů
  z ECSS jako práh, pod kterým tvor nástroj jako zbraň nepochopí.
  U zvířat je to nízká hodnota, ne neaplikovatelná, takže práh je
  porovnání skóre, ne výjimka pro druh.
- Dovednost: naučená schopnost zacházet s typem nástroje, získaná
  učením, nápodobou nebo výcvikem. Bez dovednosti nástroj funguje
  hůř, ne vůbec, pokud to Jan nerozhodne jinak (ZBR-03).
- Kultura a znalosti: některé nástroje předpokládají znalost výroby
  a použití, která se předává učením a artefakty. Tvor bez znalosti
  nástroj najde, ale nevyrobí a nemusí poznat jeho účel.

### 2.3 Předpoklady zbraně

Každý nástroj jako předmět deklaruje požadavky jako data: typ
úchopu, počet částí těla, minimální velikost a sílu, práh používání
nástrojů a typ dovednosti. Použitelnost je pak porovnání požadavků
předmětu s anatomickým profilem, vlastnostmi a dovednostmi tvora,
ne tabulka povolených druhů. Nový druh z katalogu ECSS tím získá
použitelné nástroje sám podle svých parametrů, stejně jako se řadí
na škály, a nový nástroj se zařadí podle požadavků bez úpravy kódu
druhů. To je stejný princip proti lapsům jako u převodníku: opice
s úchopem a dostatečným používáním nástrojů nůž použije, kůň
s kopyty ne, a nemusí to nikdo ručně vyjmenovávat.

## 3. Vazba na moduly

- M02 tělo a atributy: anatomický profil, části těla, úchop,
  vrozené zbraně jako data druhu z ECSS.
- M11 boj: volba zbraně, útok vrozenou zbraní nebo nástrojem,
  vzorce útočného a obranného čísla berou parametry zvolené zbraně.
  Zástupný boj řezu 6 se tím nahradí v bodech, které plán řezu 6
  označuje jako zástupné, zejména průběh boje a výsledek zvenku.
- M12 zdraví: zranění částí těla omezuje vrozené zbraně i úchop,
  zranitelnosti jako násobky podle typu poškození.
- M15 lidské schopnosti a učení: dovednosti s nástroji a znalost
  výroby.
- M17 inventář: nástroje jako předměty, vybavená zbraň a zbroj.
- M06 rozhodování: boj jako přerušení činností podle řezu 6,
  bojový duch jako práh ochoty bojovat a útěku.

## 4. Návrhy k rozhodnutí Jana

- **ZBR-01 Dvě skupiny a nevylučování.** Doporučení: vrozené zbraně
  z anatomie a nástroje jako předměty jsou dvě skupiny, tvor může
  mít obě a v boji volí. Zamítnutá alternativa: jedna skupina
  zbraní, kde se přirozená zbraň zapisuje jako předmět v inventáři.
- **ZBR-02 Použitelnost z požadavků, ne ze seznamu druhů.**
  Doporučení: nástroj deklaruje požadavky na úchop, počet částí,
  velikost, sílu a používání nástrojů a použitelnost se počítá
  porovnáním s profilem tvora. Zamítnutá alternativa: povolené
  druhy vyjmenované u každé zbraně.
- **ZBR-03 Dovednost jako měkký práh.** Doporučení: bez dovednosti
  nástroj funguje hůř, tvrdý práh je jen anatomie a používání
  nástrojů. Zamítnutá alternativa: bez dovednosti nástroj použít
  nejde vůbec.
- **ZBR-04 Jed jako vrozená zbraň.** Doporučení: jed, žihadlo
  a podobné jsou vrozené zbraně s typem poškození a vlastní
  mechanikou účinku v M12, ne zvláštní skupina. Zamítnutá
  alternativa: jed jen jako zranitelnost a stav, ne zbraň.
- **ZBR-05 Obrana ve stejných skupinách.** Doporučení: vrozená
  obrana (kůže, srst, krunýř) a nástroje obrany (štít, zbroj) se
  řídí stejným dělením a použitelností jako zbraně. Zamítnutá
  alternativa: obrana jen jako číslo kvality zbroje v M11.
- **ZBR-06 Pořadí vůči řezu 6 a ECSS 1C.** Doporučení: anatomie
  a rozsahy se nejdřív odladí v tabulce a v ECSS 1C, zbraně
  a skutečný boj se navrhnou až nad nimi jako sladění plánu řezu 6
  s tehdejším kódem, ne jako další zástupná vrstva. Zamítnutá
  alternativa: zbraně implementovat hned do zástupného boje.
