dobasok = [3, 1, 1, 2, 1, 5, 5, 4, 4, 4, 1, 2, 3, 6, 4, 6, 1, 4]
pozicio = 0
utvonal = []
letraraLepett = 0

for dobas in dobasok:
    pozicio += dobas
    if pozicio % 10 == 0:
        pozicio -= 3
        letraraLepett += 1
    utvonal.append(pozicio)

print("2.Feladat")
print(" ".join(map(str, utvonal)))

print("3.Feladat")
print(f"A játék során {letraraLepett} alkalommal lépett létrára.")

print("4.feladat")
if pozicio >= 45:
    print("A játékot befejezte.")
else:
    print("A játékot abbahagyta.")
