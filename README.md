# Daugiagijė Slaptažodžių Parinkimo Programa (SHA-256)

Ši programa skirta pademonstruoti, kaip galima paspartinti procesoriaus darbą naudojant daugiagijiškumą (angl. multi-threading), lyginant vienos gijos ir kelių gijų veikimo greitį.

## Pagrindinės Funkcijos
* **Platus simbolių rinkinys:** Programa naudoja mažąsias, didžiąsias raides ir skaičius (`[a-zA-Z0-9]`).
* **Akloji paieška:** Programa iš eilės tikrina derinius nuo 1 iki 6 simbolių ilgio, iš anksto nežinodama slaptažodžio.
* **Neužšalanti vartotojo sąsaja:** Paieška vyksta fone, todėl programos langas neužstringa ir išlieka valdomas.
* **Greitas stabdymas:** Suradus teisingą slaptažodį, visos kitos gijos iškart sustabdomos naudojant `CancellationToken`.

## Reikalavimų Atitikimas (Kaip veikia kodas)
1. **Procesoriaus branduolių riba:** Programa naudoja tik `(CPU branduoliai - 1)` gijų skaičių, kad neperkrautų kompiuterio.
2. **Kodo atskyrimas:** Slaptažodžių generavimas (`CombinationGenerator`) ir tikrinimas (`HashValidator`) yra visiškai atskirti vienas nuo kito.
3. **Darbo padalinimas:** Abėcėlė padalinama gijoms naudojant liekanos operaciją (`%`), todėl gijos netikrina tų pačių derinių.

## [2 Versija] Atlikta: Šifravimo ir tikrinimo logika
Šioje stadijoje į projektą įtraukti pradiniai kriptografiniai failai:
* **PasswordHasher.cs**: Prideda druską (salt) prie teksto ir sugeneruoja SHA-256 maišos kodą.
* **PasswordGenerator.cs**: Sukuria atsitiktinį 4–5 simbolių slaptažodį testavimui.
* **HashValidator.cs**: Klasė, kuri palygina spėjamą slaptažodį su tikruoju taikiniu.

## [3 Versija] Atlikta: Paieškos algoritmas ir gijų valdymas
Šioje stadijoje realizuotas pagrindinis brute-force variklis:
* **CombinationGenerator.cs**: Sukurti paprasti `foreach` ciklai (1-6 simbolių), kurie ieško slaptažodžio be išankstinio ilgio žinojimo.
* **BruteForceEngine.cs**: Daugiagijis valdiklis, kuris naudoja `(CPU branduoliai - 1)` gijų skaičių, padalina abėcėlę gijoms naudojant `%` ir naudoja `CancellationToken` momentiniam stabdymui.

## [4 Versija] Atlikta: Sutvarkyta UI 
Šioje stadijoje yra realizuojam visų mygtukų sujungimas su programos kodu
