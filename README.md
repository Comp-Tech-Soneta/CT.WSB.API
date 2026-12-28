# CT.WSB.API

Dodatek API do enova365. Ta kopia jest przygotowywana do weryfikacji zgodności; nie potwierdzono jej działania produkcyjnego.

## Wymagania

- .NET SDK 10 i `net10.0`;
- Soneta.Sdk 1.1.5 (global.json);
- pakiety Soneta 2612.0.0 i dostęp do odpowiedniego źródła NuGet.

## Kompilacja i testy

```sh
dotnet build CT.WSB.API.sln --configuration Release
dotnet test CT.WSB.API.Tests/CT.WSB.API.Tests.csproj --configuration Release
```

Trzy testy NUnit dotyczą opakowywania wyników i błędów; nie są testami HTTP ani integracyjnymi na bazie enova365. Nie zweryfikowano działania dodatku w instalacji 2612.0.0 ani przebiegu usługi weryfikacyjnej. Przed rejestracją należy przygotować odpowiednie testy Soneta.Test i uruchomić je na odizolowanym środowisku testowym.

## Bezpieczeństwo i publikacja

Przed udostępnieniem repozytorium należy sprawdzić poufność kodu i danych oraz prawa do ich publikacji. Nie umieszczać w nim haseł, tokenów, kluczy ani danych produkcyjnych. Build zgłaszał ostrzeżenie NU1903 dotyczące Microsoft.Bcl.Cryptography 10.0.2; wymaga ono oceny i obsługi przed wdrożeniem. Dostęp usługi do prywatnego repozytorium należy skonfigurować oddzielnie.
