# 1. feladat
print("1. feladat")
aktivitas = input("Adja meg az aktivitását: ")

# 2. feladat
print("2. feladat")
elertTavolsag = 0
uszas = False
gyaloglas = False
futas = False
kerekparozas = False

if aktivitas:
    for c in aktivitas:
        if c == 'U':
            elertTavolsag += 1
            uszas = True
        elif c == 'G':
            elertTavolsag += 1
            gyaloglas = True
        elif c == 'F':
            elertTavolsag += 2
            futas = True
        elif c == 'K':
            elertTavolsag += 10
            kerekparozas = True

print(f"Az elért távolság: {elertTavolsag} km.")

# 3. feladat
print("3. feladat")
jutalom = 0
if uszas and gyaloglas and futas and kerekparozas:
    jutalom = 10
    print("Bravó! Jutalma még 10 km.")
else:
    print("Nem jár jutalom.")

# 4. feladat
print("4. feladat")
vegsoEredmeny = elertTavolsag + jutalom
uzenet = "Gratulálok, kihívás teljesítve!" if vegsoEredmeny >= 40 else "Legközelebb sikerül!"
print(f"Eredménye: {vegsoEredmeny} km. {uzenet}")
