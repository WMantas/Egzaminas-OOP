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