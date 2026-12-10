# Opakování – cykly while, do-while, for

## A) While

Připomínka: `while (podminka) { ... }` opakuje, dokud podmínka platí.
Cyklus lze ukončit i zevnitř pomocí `break`.

### Úloha 1 – Pokladna
Uživatel postupně zadává ceny položek v nákupu. Zadáním `0` nákup ukončí.
Program vypíše, kolik položek bylo zakoupeno a kolik stojí celý nákup.

### Úloha 2 – PIN
V programu je uložený PIN. Uživatel má **3 pokusy** na jeho zadání.
Při správném PINu program vypíše „Přístup povolen“ a skončí.
Po třetím špatném pokusu vypíše „Karta zablokována“.
Po každém špatném pokusu vypiš, kolik pokusů zbývá.

### Úloha 3 – Prasátko
Uživatel zadá, kolik chce naspořit. Každý týden dá do prasátka 150 Kč.
Program vypíše, za kolik týdnů bude mít naspořeno a kolik v prasátku nakonec bude.
Uživatel tady nic dalšího nezadává – cyklus běží jen podle podmínky.

### Úloha 4 – Tankování
Nádrž auta má 50 litrů a je prázdná. Uživatel opakovaně zadává, kolik litrů natankuje.
Když by natankované množství nádrž přeplnilo, program vypíše „Nevejde se, zbývá místo jen na X l“
a tankování nezapočítá. Jakmile je nádrž plná, program vypíše „Plná nádrž“ a skončí.

## B) Do-while

Připomínka: `do { ... } while (podminka);` proběhne **vždy aspoň jednou** – podmínka se kontroluje až na konci.
Nezapomeň na středník za `while (...)`.

### Úloha 5 – Platná známka
Program se ptá na známku tak dlouho, dokud uživatel nezadá číslo 1–5.
Při neplatném vstupu vypíše „Známka musí být 1–5“. Nakonec vypíše zadanou známku.

### Úloha 6 – Hádej číslo
Počítač si vylosuje číslo 1–100. Uživatel hádá, dokud se netrefí.
Po každém pokusu program napoví „Více“ nebo „Méně“.
Na konci vypíše, na kolikátý pokus uživatel číslo uhodl.

### Úloha 7 – Tři orli
Program hází mincí (orel / panna), dokud nepadnou **tři orli za sebou**.
Každý hod vypíše a nakonec vypíše, kolik hodů to trvalo.

### Úloha 8 – Převodník teplot
Uživatel zadá teplotu ve °C a program ji převede na °F (`F = C * 9 / 5 + 32`).
Pak se zeptá „Chceš pokračovat? (a/n)“ a při odpovědi `a` vše zopakuje.

## C) For

Připomínka: `for (int i = start; podminka; krok)`. Krok nemusí být jen `i++` – může být `i += 3` nebo `i--`.

### Úloha 9 – Start rakety
Program vypíše odpočet od 10 do 1 a pak „Start!“.

### Úloha 10 – Lichá čísla pozpátku
Vypiš lichá čísla od 99 dolů do 1.
Udělej to dvakrát: jednou s podmínkou uvnitř cyklu, jednou jen pomocí kroku cyklu.

### Úloha 11 – Násobilka
Uživatel zadá číslo. Program vypíše jeho násobilku od 1 do 10 ve tvaru `7 × 3 = 21`.

### Úloha 12 – Součet a součin
Uživatel zadá číslo `n`. Program vypíše součet všech čísel od 1 do `n`
a součin všech čísel od 1 do `n` (faktoriál).
Pro kontrolu: pro `n = 5` je součet 15 a součin 120.
Vyzkoušej `n = 20` a `n = 30`. Co se stalo se součinem? Proč?

### Úloha 13 – Prvočíslo
Uživatel zadá číslo. Program spočítá, kolik má dělitelů, a vypíše, jestli je to prvočíslo
(prvočíslo má právě 2 dělitele – 1 a samo sebe).

## D) Výpis a kreslení

### Úloha 14 – Výčet
Uživatel zadá číslo `n`. Program vypíše čísla od 1 do `n` na jeden řádek oddělená čárkou,
za posledním číslem bude tečka: `1, 2, 3, 4, 5.`

### Úloha 15 – Násobky na řádky
Vypiš násobky 3 od 3 do 150 tak, aby na každém řádku bylo **8 čísel**.
Pozor: tentokrát nejde o hodnotu čísla, ale o to, kolik čísel už je na řádku.

### Úloha 16 – Vzorek
Uživatel zadá délku. Program vykreslí řádek o dané délce, ve kterém se střídají znaky `=` a `-`:
`=-=-=-=-=-`

### Úloha 17 – Ukazatel průběhu
Uživatel zadá procenta (0–100). Program vykreslí ukazatel o šířce 20 znaků:
`[##########----------] 50 %`
Kolik znaků `#` patří k 50 %? A ke 33 %?

## E) Pro rychlejší

### Úloha 18 – FizzBuzz
Vypiš čísla 1–100. Místo čísel dělitelných 3 vypiš „Fizz“, místo dělitelných 5 „Buzz“
a místo dělitelných 3 i 5 „FizzBuzz“. Pozor na pořadí podmínek.

### Úloha 19 – Ciferný součet
Uživatel zadá kladné celé číslo. Program vypíše součet jeho číslic (pro `4096` je to 19).
Nepracuj s textem – použij `% 10` a `/ 10`.

### Úloha 20 – Statistika kostky
Program hodí kostkou 600× a vypíše, kolikrát padlo každé číslo 1–6.
Kolikrát by mělo padnout každé číslo „v ideálním případě“? Jak moc se výsledek liší?

### Úloha 21 – Obdélník
Uživatel zadá šířku a výšku. Program vykreslí obdélník z hvězdiček.
Bonus: vykresli obdélník, který je uvnitř prázdný (hvězdičky jen po obvodu).
