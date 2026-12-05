# TODODodo — checklist datového modelu

Co doplnit a dospecifikovat. Model a katalog: [Organismus.md](Organismus.md).

Stav oblastí: **1 odsouhlasení polí čeká** (identita je rozepsaná, ne potvrzená). **2–8 jsou kostra.**

## 0. Architektura

- [ ] Odsouhlasit `SpeciesDefinition` / `AnimalGenetics` / `AnimalInstance`
- [ ] Odsouhlasit schéma parametru (`Owner`, `Storage`)
- [ ] Vzorec dědičnosti (`AnimalGenetics`) — není
- [ ] Později zobecnit na lidi a nestvůry (teď mimo rozsah)

## 1. Identita a herní skupiny

- [x] Biologickou taxonomii (čeleď, kmen…) **neukládat** — jen druh + `AnimalGroups`
- [ ] Odsouhlasit startovní `AnimalGroupCatalog` (`prace`, `dravec`, `humanoid`, `lovna_zver`, `hrozba`, …)
- [ ] Mapování Resources `Role` ↔ `AnimalGroups` (1:1 nebo více značek)
- [ ] Odsouhlasit enumy (`AnimalSex`, `LifeStage`, …)
- [ ] Prahy `LifeStage` z `AgeDays` podle druhu
- [ ] `tlupa` → `SocialStructure` (Family vs Herd)
- [ ] DietType navíc vs jen tři hodnoty
- [ ] `Cathemeral` vs Resources `Aktivita`
- [ ] Váha výskytu (hlavní vs vzácný)

## 2. Biologie

- [ ] Rozsah atributů **zvířat** (humanoid 1–21, nestvůra 1–40 — zvíře chybí)
- [ ] Kotvy významu atributů kromě Síly (vzor DD **kůň**: Odolnost 10, Inteligence 1). Laň bojový řádek **nemá**
- [ ] Bestiář DD je podmnožina modelu — doplnit u koně potřeby, social, části; nerozšiřovat model na 12 polí bestiáře
- [x] `SizeClass` A0–E + rozměry/hmotnost (`BodyMetrics`) — 1 sáh = 1 m, 1 coul = 1 cm
- [ ] Pravidlo dopočtu `SizeClass` z výšky/délky; nosnost ↔ Síla
- [ ] Pohyblivost, vytrvalost, bojovnost, útočné/obranné číslo, preset zranitelnosti „zvíře“
- [ ] Co určuje hod v pásmu životů **1–6** za úroveň
- [ ] Násobiče zranitelnosti pro stupně 33–40 (bonus atributů); násobič útoku vs bonus atributu nesplést
- [ ] Únava: uložená (`ZivaBytost`) vs **dopočítaná** — sjednotit
- [ ] Termoregulace, dýchání, vylučování, bolest
- [ ] Mana u živočichů (default 0)
- [ ] Sémantika atributů (síla → nosnost) — mimo tabulku bonusů

### 2b. Fyziologie — čas, hlad, žízeň, trávení

Detail: [Organismus.md — Fyziologie](Organismus.md#fyziologie--čas-hlad-žízeň-trávení).

- [x] Oddělit Hunger / Thirst / Digestion / Metabolism
- [x] Časová škála: 1 herní den = 24 reálných minut (`TimeScale = 60`)
- [x] Trávení: jednoduchý zásobník
- [x] Druhové sazby: **společný základ + druhové modifikátory**
- [ ] Odsouhlasit pole ve Fyziologii + enumy `HungerLevel` / `ThirstLevel` / `DigestionStatus`
- [ ] Čísla BaseDefaults (šablony diet / velikost)
- [ ] Modifikátory pro kůň / jelen / vlk
- [ ] Důsledky prahů žízně
- [ ] Teplotní modifikátor ztrát vody
- [ ] Spánek: `r, k` na stejném WorldTime
- [ ] Offline skok Δt (analytika / dělený krok)

## 3. Needs

- [ ] Mapování `NeedId` → `Hunger.Value` / `Thirst.Value` (bez druhé kopie)
- [ ] Priorita potřeb zvířete (t1180) vs váhy `NeedProfile`
- [ ] Decay spánku a dalších Basic potřeb (žízeň sazby ve fyziologii)
- [ ] Které potřeby jsou jen drive bez uložené veličiny

## 4. Psychologie

- [ ] Vzorec `Effective = clamp(Innate + Acquired)`
- [ ] Profil emocí druhu (co se u vlka / jelena nepoužívá)
- [ ] `Stres` / `Stesti` → Mood nebo Mental health
- [ ] Pole `MentalHealthState`
- [ ] Mood faktory jako data (`MoodFactorCatalog`), ne pevné property

## 5. Social

- [ ] Rozdělit `RelationshipType` (typ vazby zvlášť, rivalita / nepřátelství zvlášť)
- [ ] Friendship a Love: skóre, typ, nebo obojí
- [ ] Které osy hierarchie platí u samotáře
- [ ] Signály komunikace (`CommunicationSignalCatalog`) — prázdné

## 6. Reprodukce

- [ ] Kdo smí být partner (pohlaví, druh, příbuznost)
- [ ] Říje / sezóna
- [ ] Rodičovská péče: Need vs stav vs aktivita
- [ ] Sladit `BrezostDny` / `PocetMladat` s `Zivocichove`

## 7. Behavior

- [ ] Pořadí činností, když se potřeby bijí
- [ ] Minimální sada aktivit zvěře (potrava, voda, útěk, stádo, odpočinek, migrace)
- [ ] Typ cíle aktivity (entita, bod, skupina)
- [ ] Algoritmus DecisionMaking nepsat, dokud nejsou vstupy uzavřené

## 8. Memory a Learning

- [ ] Decay vzpomínek
- [ ] Kapacita
- [ ] `MemoryKindCatalog` — nechat otevřený
- [ ] Učení dovedností hráče (učitel − 5) sem nepatří

## Mimo tento model

Budovy, obchod, suroviny, rostliny, nářadí, recepty a inventář zůstávají v katalogu v [Organismus.md](Organismus.md) a v Resources. Sem do datového modelu živočichů se nepřenášejí.
