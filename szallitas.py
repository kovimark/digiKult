csomagok = [16, 8, 9, 4, 3, 2, 4, 7, 7, 12, 3, 5, 4, 3, 2]

print("2. feladat")
ossztomeg = sum(csomagok)
print(f"A targyak tomegenek osszege: {ossztomeg} kg")

print("3. feladat")
dobozok = []
aktualis_doboz = 0

for tomeg in csomagok:
	if aktualis_doboz + tomeg <= 20:
		aktualis_doboz += tomeg
	else:
		dobozok.append(aktualis_doboz)
		aktualis_doboz = tomeg

dobozok.append(aktualis_doboz)

print("A dobozok tartalmanak tomege (kg):", *dobozok)
print(f"A szukseges dobozok szama: {len(dobozok)}")
