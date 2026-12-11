# Opakování – jednorozměrná pole

Připomínka: `int[] pole = new int[10];` vytvoří pole 10 celých čísel, na začátku jsou všechna `0`.
Prvky jsou očíslované od `0` do `pole.Length - 1`. Celé pole projdeš cyklem
`for (int i = 0; i < pole.Length; i++)`.

**Nové:** pole jde vytvořit rovnou i s hodnotami: `int[] cisla = { 4, 8, 15, 16, 23 };`
Stejně fungují i pole jiných typů, např. `double[]` nebo `string[]`.

## A) Vytvoření a naplnění

### Úloha 1 – Mocniny dvojky
Vytvoř pole 16 čísel, ve kterém bude na pozici `i` číslo 2 na `i`-tou: `1, 2, 4, 8, 16, …`
Nepoužívej `Math.Pow` – každý prvek spočítej z předchozího. Pole vypiš.

### Úloha 2 – Teploty v týdnu
Uživatel zadá 7 teplot (jednu za každý den). Program je uloží do pole a teprve potom
je všechny vypíše ve tvaru `Den 1: 5 °C`.

### Úloha 3 – Lichá čísla
Uživatel zadá `n`. Program vytvoří pole o `n` prvcích a naplní ho lichými čísly `1, 3, 5, …`

### Úloha 4 – Pozice, nebo hodnota?
Naplň pole 20 náhodnými čísly od 1 do 50 a vypiš ho.
Pak vypiš jen prvky na **sudých pozicích** (indexech) a nakonec jen **sudá čísla**.
Proč jsou ty dva výpisy jiné?

## B) Výpočty nad polem

### Úloha 5 – Body z testu
Uživatel zadá počet studentů a pak body každého z nich (0–50).
Program vypíše součet bodů, průměr (jako desetinné číslo) a kolik studentů má **nad průměrem**.
Proč se tahle úloha bez pole dělá špatně?

### Úloha 6 – Nejlepší a nejhorší hráč
Ve hře se dá dostat i záporné skóre. Naplň pole 15 náhodnými čísly od −100 do 500.
Najdi nejvyšší a nejnižší skóre a vypiš, na které pozici v poli jsou.
Jakou hodnotou začneš hledání? Proč ne nulou?

### Úloha 7 – Kolikrát tam je?
Naplň pole 25 náhodnými číslicemi 0–9. Uživatel zadá číslici a program vypíše,
kolikrát se v poli vyskytuje a na kterých pozicích.

### Úloha 8 – Krokoměr
Pole obsahuje počet kroků za 30 dní (náhodně 2 000 až 15 000).
Program vypíše, kolik dní byl splněný cíl 10 000 kroků a jaká byla
**nejdelší série** dní po sobě, kdy byl cíl splněný.

## C) Hledání a přesouvání

### Úloha 9 – Pozpátku
Na konci hodiny jsme vypisovali pole pozpátku ručně po jednotlivých prvcích.
Udělej to cyklem – pro pole libovolné délky.

### Úloha 10 – Otočení
Vytvoř nové pole, ve kterém budou prvky původního pole v opačném pořadí.
Bonus: otoč pole **na místě**, bez druhého pole (prohazováním prvků).

### Úloha 11 – Je tam?
Uživatel zadá číslo. Program zjistí, jestli v poli je, a vypíše pozici jeho **prvního** výskytu.
Když tam není, vypíše „Číslo v poli není“. Jakmile číslo najdeš, dál nehledej.

### Úloha 12 – Kolotoč
Posuň všechny prvky pole o jedno místo doprava, poslední prvek se přesune na začátek:
`{ 1, 2, 3, 4, 5 }` → `{ 5, 1, 2, 3, 4 }`

### Úloha 13 – Je seřazené?
Program zjistí, jestli je pole seřazené od nejmenšího po největší, a vypíše „Seřazené“ nebo „Neseřazené“.
Vyzkoušej ho na několika různých polích.

## D) Dvě pole

### Úloha 14 – Kopie
Zkopíruj pole cyklem do nového pole stejné délky. Pak změň jeden prvek v kopii – změnil se i originál?
Teď místo cyklu napiš `int[] kopie = original;` a zkus to znovu. Co se stalo? Proč?

### Úloha 15 – Nákup ve dvou obchodech
Máš dvě pole stejné délky: ceny zboží v obchodě A a ceny téhož zboží v obchodě B.
Vytvoř třetí pole s levnější cenou pro každou položku a vypiš, kolik celý nákup stojí,
když každou věc koupíš tam, kde je levnější.

### Úloha 16 – Spojení
Máš pole o 5 prvcích a pole o 3 prvcích. Spoj je do nového pole o 8 prvcích
(nejdřív prvky prvního pole, pak druhého).

## E) Pro rychlejší

### Úloha 17 – Sloupcový graf
Naplň pole 10 náhodnými čísly od 1 do 20. Pro každé číslo vykresli řádek z hvězdiček:
`7: *******`

### Úloha 18 – Sportka
Vylosuj 6 čísel od 1 do 49 a ulož je do pole tak, aby se žádné číslo neopakovalo.

### Úloha 19 – Stříbrná medaile
Najdi v poli **druhé největší** číslo. Pole projdi jen jednou.
Co když je největší číslo v poli dvakrát?

### Úloha 20 – Seřazení
Seřaď pole od nejmenšího po největší. Nepoužívej `Array.Sort` – opakovaně procházej pole
a prohazuj sousední prvky, které jsou ve špatném pořadí.

### Úloha 21 – Prvočísla sítem
Vypiš všechna prvočísla do 100 pomocí pole `bool[]` (**nové:** pole hodnot `true` / `false`, na začátku jsou všechny `false`).
Postupně škrtej násobky 2, 3, 5, … – co nakonec zůstane neškrtnuté, je prvočíslo.
