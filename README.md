# Tanári Elszámolólap Készítő

## A program célja

A program célja, hogy egy excel fájlban tárolt tanítási órák adatai alapján automatikusan tanári elszámolólapokat készítsen PDF formátumban.

A program megkönnyíti az adminisztrációt, mivel a megtartott órákat tanáronként összesíti, kiszámolja a kifizetendő összeget, majd minden tanár számára külön PDF dokumentumot hoz létre.

## A program használata

A program indításakor két adatot kell megadni:

| Bekért adat | Leírás |
|---|---|
| Excel fájl neve | A feldolgozandó excel fájl neve vagy elérési útja. |
| Óradíj | Egy megtartott tanítási órára járó összeg forintban. |

A program ezután automatikusan feldolgozza az excel fájl adatait.

## A program működése

A program beolvassa az excel fájl első munkalapját, majd megkeresi a megtartott órákat.

A feldolgozás során:
- Csak a **„Megtartott óra”** állapotú sorokat veszi figyelembe.
- Helyettesítés esetén a helyettesítő tanár nevét használja.
- Figyelmen kívül hagyja azokat a sorokat, amelyekhez nem tartozik tanárnév.
- Tanáronként csoportosítja az órákat.
- Összesíti az órák számát osztály és tantárgy szerint.
- Kiszámolja a tanáronként kifizetendő bruttó összeget.

## Elkészült PDF-ek

Minden tanár számára külön PDF elszámolólap készül.

A dokumentum az alábbi adatokat tartalmazza:

| Adat | Tartalom |
|---|---|
| Iskolai adatok | Az intézmény neve és címe |
| Tanár neve | Az elszámolásban szereplő oktató neve |
| Osztály és csoport | Az érintett osztály vagy csoport |
| Tantárgy | A megtartott óra tantárgya |
| Órák száma | Az adott tantárgyhoz és osztályhoz tartozó órák száma |
| Időpontok | A megtartott órák dátumai |
| Összesítés | Az összes megtartott óra száma |
| Kifizetendő összeg | A tanárnak járó bruttó összeg |

## A PDF-ek mentése

Az elkészült PDF-fájlok automatikusan az **Elszamololapok** nevű mappába kerülnek.

Minden fájl neve az adott tanár nevéből készül, így az elszámolólapok könnyen azonosíthatók és külön-külön is megnyithatók.

## Használat lépésről lépésre

1. Indítsd el a programot.
2. Add meg a feldolgozandó excel fájl nevét vagy elérési útját.
3. Add meg az óradíjat forintban.
4. Várd meg, amíg a program feldolgozza az adatokat.
5. A kész elszámolólapokat keresd az **Elszamololapok** mappában.

---

A program segítségével a tanári órák összesítése és az elszámolólapok elkészítése gyorsan, automatikusan és tanáronként külön dokumentumban történik.