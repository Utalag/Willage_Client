# ECSS přehled škál

Generováno z ECSS, needitovat ručně. Hodnoty a kotvy jsou pracovní
odhady kalibrace, ne doladěná kalibrace. Stupně jsou jen nezávazný
náhled pro porovnání s pravidly Dračího doupě.

Model ecss-model-2b-1, katalog ecss-katalog-2b-1, odchylky ecss-odchylky-willage-1, adaptér ecss-adapter-willage-2b-4.
Otisk vstupů 88f718841635786764cad1bcabf024349f5d7691f8504d024394e20a173b2262.

| Entita | agility skóre / kategorie / pořadí / pokrytí | appearance skóre / kategorie / pořadí / pokrytí | charisma skóre / kategorie / pořadí / pokrytí | endurance skóre / kategorie / pořadí / pokrytí | explosiveness skóre / kategorie / pořadí / pokrytí | ground_movement skóre / kategorie / pořadí / pokrytí | hearing skóre / kategorie / pořadí / pokrytí | intelligence skóre / kategorie / pořadí / pokrytí | smell skóre / kategorie / pořadí / pokrytí | strength skóre / kategorie / pořadí / pokrytí | vision skóre / kategorie / pořadí / pokrytí | náhled stupňů |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| clovek | 400 (355-445) / human_level / 4 / 1.00 | 400 / human_level / 1 / 1.00 | 400 / human_level / 1 / 1.00 | 400 (360-440) / human_level / 2 / 1.00 | 400 (355-445) / human_level / 4 / 1.00 | 400 (360-440) / human_level / 4 / 1.00 | 240 (205-275) / low / 4 / 1.00 | 430 (385-475) / human_level / 2 / 1.00 | 306.8 (256.8-356.8) / below_human / 4 / 1.00 | 400 (355-445) / human_level / 3 / 1.00 | 478.8 (443.8-513.8) / human_level / 2 / 1.00 | base_mobility 11, endurance 11, intelligence 12, strength 11 (náhled, nezávazné) |
| jelen_evropsky | 500 (455-545) / above_human / 3 / 1.00 | bez skóre | bez skóre | 390 (350-430) / below_human / 4 / 1.00 | 600 (555-645) / exceptional / 3 / 1.00 | 534.5 (494.5-574.5) / above_human / 3 / 1.00 | 333.3 (298.3-368.3) / below_human / 3 / 1.00 | 101.9 (56.9-146.9) / low / 4 / 1.00 | 551.8 (501.8-601.8) / above_human / 2 / 1.00 | 486.5 (441.5-531.5) / human_level / 1 / 1.00 | 402.7 (367.7-437.7) / human_level / 5 / 1.00 | base_mobility 15, endurance 11, intelligence 1, strength 14 (náhled, nezávazné) |
| vlk_obecny | 580 (535-625) / above_human / 2 / 1.00 | bez skóre | bez skóre | 434.7 (394.7-474.7) / human_level / 1 / 1.00 | 700 (655-745) / biological_specialist / 2 / 1.00 | 542.2 (502.2-582.2) / above_human / 1 / 1.00 | 425 (390-460) / human_level / 1 / 1.00 | 158.2 (113.2-203.2) / low / 3 / 1.00 | 741.7 (691.7-791.7) / biological_specialist / 1 / 1.00 | 414.5 (369.5-459.5) / human_level / 2 / 1.00 | 567.5 (532.5-602.5) / above_human / 1 / 1.00 | base_mobility 15, endurance 12, intelligence 1, strength 11 (náhled, nezávazné) |
| zajic_polni | 700 (655-745) / biological_specialist / 1 / 1.00 | bez skóre | bez skóre | 302.7 (262.7-342.7) / below_human / 5 / 1.00 | 733.3 (688.3-778.3) / biological_specialist / 1 / 1.00 | 539.7 (499.7-579.7) / above_human / 2 / 1.00 | 400 (365-435) / human_level / 2 / 1.00 | 78.3 (33.3-123.3) / negligible / 5 / 1.00 | 399.9 (349.9-449.9) / below_human / 3 / 1.00 | 58.9 (13.9-103.9) / negligible / 5 / 1.00 | 409 (374-444) / human_level / 4 / 1.00 | base_mobility 15, endurance 9, intelligence 1, strength 2 (náhled, nezávazné) |

## Anatomie

Vnořený profil objektů a entit těla jako pracovní odhad podle R2-18. Volné části
se odvozují v jádru ECSS podle R2-17 a R2-27, v datech nejsou.

| Entita | Úchop | Částí schopných úchopu | Volné části | Objekty a entity těla |
| --- | --- | --- | --- | --- |
| clovek | plny | 2 | 2 | trup/standardni x1 (obrana) vitální obrana kuze; hlava/standardni x1 (smysl) vitální obrana kuze; oci x2/objekt (smysl) obrana kuze; usi x2/objekt (smysl) obrana kuze; usta x1/objekt (utok+smysl) obrana kuze; koncetina/ruka x2 (uchop+utok) obrana kuze; koncetina/noha x2 (pohyb+utok) obrana kuze |
| clovek_lidsky_strop | plny | 2 | 2 | trup/standardni x1 (obrana) vitální obrana kuze; hlava/standardni x1 (smysl) vitální obrana kuze; oci x2/objekt (smysl) obrana kuze; usi x2/objekt (smysl) obrana kuze; usta x1/objekt (utok+smysl) obrana kuze; koncetina/ruka x2 (uchop+utok) obrana kuze; koncetina/noha x2 (pohyb+utok) obrana kuze |
| jelen_evropsky | zadny | 0 | 0 | trup/standardni x1 (obrana) vitální obrana srst; hlava/standardni x1 (smysl) vitální obrana srst; oci x2/objekt (smysl) obrana srst; usi x2/objekt (smysl) obrana srst; usta x1/objekt (smysl) obrana srst; parohy x2/objekt (utok+obrana) obrana zadna; koncetina/noha x4 (pohyb+utok) obrana srst; ocas/dlouhy x1 obrana srst |
| vlk_obecny | castecny | 1 | 1 | trup/standardni x1 (obrana) vitální obrana srst; hlava/standardni x1 (smysl) vitální obrana srst; oci x2/objekt (smysl) obrana srst; usi x2/objekt (smysl) obrana srst; usta x1/objekt (uchop+utok) obrana srst; koncetina/noha x4 (pohyb+utok) obrana srst; ocas/dlouhy x1 obrana srst |
| zajic_polni | zadny | 0 | 0 | trup/standardni x1 (obrana) vitální obrana srst; hlava/standardni x1 (smysl) vitální obrana srst; oci x2/objekt (smysl) obrana srst; usi x2/objekt (smysl) obrana srst; usta x1/objekt (smysl) obrana srst; koncetina/noha x4 (pohyb+utok) obrana srst; ocas/kratky x1 obrana srst |

## Neskorované surové hodnoty

Tělo, výživa a další fyzikální hodnoty bez univerzálního skóre schopnosti.

| Entita | daily_energy_kj | daily_water_ml | energy_store_days | flee_safe_distance_m (průchozí hodnota M06, adaptér negeneruje) | height_m | height_max_m | height_min_m | intake_rate_kj_per_hour | length_m | length_max_m | length_min_m | lifespan_days | mass_kg | mass_max_kg | mass_min_kg | sleep_hours | stomach_capacity_kj | stomach_emptying_hours |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| clovek | 13150 kJ/day | 2500 ml/day | 5 day | 35 m | 1.75 m | 1.95 m | 1.55 m | 3156 kJ/h | 0.5 m | | | 26645 day | 81 kg | 110 kg | 50 kg | 8 h | 7890 kJ | 5 h |
| clovek_lidsky_strop | 13150 kJ/day | 2500 ml/day | 5 day | 35 m | 1.75 m | 1.95 m | 1.55 m | 3156 kJ/h | 0.5 m | | | 26645 day | 81 kg | 110 kg | 50 kg | 8 h | 7890 kJ | 5 h |
| jelen_evropsky | 27000 kJ/day | 12000 ml/day | 5 day | 30 m | 1.1 m | 1.5 m | 1.2 m | 10152 kJ/h | 1.4 m | 2.5 m | 1.6 m | 3833 day | 120 kg | 300 kg | 120 kg | 8 h | 25380 kJ | 21 h |
| vlk_obecny | 16300 kJ/day | 2400 ml/day | 5 day | 30 m | 0.8 m | 0.95 m | 0.7 m | 26406 kJ/h | 1.1 m | 1.6 m | 1 m | 2008 day | 30 kg | 55 kg | 25 kg | 8 h | 44010 kJ | 24 h |
| zajic_polni | 3200 kJ/day | 1000 ml/day | 3 day | 20 m | 0.35 m | 0.4 m | 0.25 m | 684 kJ/h | 0.5 m | 0.7 m | 0.5 m | 913 day | 4 kg | 6.5 kg | 2.5 kg | 8 h | 284.8 kJ | 1.34 h |

## Varování a chyby

- Varování lapse_flee_below_vision: Entita clovek má bezpečnou vzdálenost útěku 35 m pod dosahem zraku 125 m, laps bezpečné vzdálenosti.
- Varování lapse_flee_below_vision: Entita clovek_lidsky_strop má bezpečnou vzdálenost útěku 35 m pod dosahem zraku 125 m, laps bezpečné vzdálenosti.
- Varování lapse_flee_below_vision: Entita jelen_evropsky má bezpečnou vzdálenost útěku 30 m pod dosahem zraku 40 m, laps bezpečné vzdálenosti.
- Varování lapse_flee_below_vision: Entita vlk_obecny má bezpečnou vzdálenost útěku 30 m pod dosahem zraku 150 m, laps bezpečné vzdálenosti.
- Varování lapse_flee_below_vision: Entita zajic_polni má bezpečnou vzdálenost útěku 20 m pod dosahem zraku 35 m, laps bezpečné vzdálenosti.
- Varování lapse_stomach_below_daily_energy: Entita clovek má kapacitu žaludku 7890 kJ pod denní energií 13150 kJ, laps výživy.
- Varování lapse_stomach_below_daily_energy: Entita clovek_lidsky_strop má kapacitu žaludku 7890 kJ pod denní energií 13150 kJ, laps výživy.
- Varování lapse_stomach_below_daily_energy: Entita jelen_evropsky má kapacitu žaludku 25380 kJ pod denní energií 27000 kJ, laps výživy.
- Varování lapse_stomach_below_daily_energy: Entita zajic_polni má kapacitu žaludku 284.8 kJ pod denní energií 3200 kJ, laps výživy.
- Varování lapse_typical_outside_range: Entita jelen_evropsky má typickou hodnotu height_m 1.1 mimo rozsah 1.2 až 1.5, laps rozměrů.
- Varování lapse_typical_outside_range: Entita jelen_evropsky má typickou hodnotu length_m 1.4 mimo rozsah 1.6 až 2.5, laps rozměrů.

## Odchylky

Žádné uplatněné odchylky.
