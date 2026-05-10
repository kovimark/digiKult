import random

szavak = ["fuvola", "csirke", "adatok", "asztal", "fogoly", "bicska",
          "farkas", "almafa", "babona", "gerinc", "dervis", "bagoly",
          "ecetes", "angyal", "boglya"]

rejtett_szo = random.choice(szavak)

megjelent_szó = ["."] * 6
tippek_szama = 0

while megjelent_szó != list(rejtett_szo):
    kijelzés = "".join(megjelent_szó)
    tipp = input("Kérem a tippet: ")
    
    if tipp == "stop":
        break
    
    tippek_szama += 1
    
    for i in range(6):
        if tipp[i] == rejtett_szo[i]:
            megjelent_szó[i] = rejtett_szo[i]
    kijelzés = "".join(megjelent_szó)
    print(f"Az eredmény: {kijelzés}")

if megjelent_szó == list(rejtett_szo):
    print(f"{tippek_szama} tippeléssel sikerült kitalálni.")
