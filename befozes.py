uvegek = [5, 2, 2, 4, 3, 2, 4, 10, 5, 5, 3, 5, 4, 3, 3]
fozottLekvar = 0

print("2.Feladat")

while True:
    try:
        fozottLekvar = int(input("Mari néni lekvárja (dl): "))
        if 0 <= fozottLekvar < 200:
            break
    except ValueError:
        pass

legnagyobbUveg = max(uvegek)
legnagyobbIndex = uvegek.index(legnagyobbUveg) + 1
print(f"{legnagyobbUveg}, {legnagyobbIndex}")

maxLekvar = sum(uvegek)
if fozottLekvar > maxLekvar:
    print("Nem lesz elég Üveg!")
else:
    print("Elég lesz az üveg!")