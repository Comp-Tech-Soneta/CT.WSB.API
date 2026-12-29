# CT.WSB.API

Dodatek API do enova365. Ta kopia jest przygotowywana do weryfikacji zgodności; nie potwierdzono jej działania produkcyjnego.

## Wymagania

- .NET SDK 10 i `net10.0`;
- Soneta.Sdk 1.1.5 (global.json);
- pakiety Soneta 2612.0.0 i dostęp do odpowiedniego źródła NuGet.

## Kompilacja

```sh
dotnet build CT.WSB.API.sln --configuration Release
```

Projekt testowy został usunięty. Repozytorium nie zawiera aktualnie testów automatycznych; działanie dodatku w instalacji 2612.0.0 i zgodność z wymaganiami usługi wymagają osobnej weryfikacji.

## Bezpieczeństwo i publikacja

Przed udostępnieniem repozytorium należy sprawdzić poufność kodu i danych oraz prawa do ich publikacji. Nie umieszczać w nim haseł, tokenów, kluczy ani danych produkcyjnych. Build zgłaszał ostrzeżenie NU1903 dotyczące Microsoft.Bcl.Cryptography 10.0.2; wymaga ono oceny i obsługi przed wdrożeniem. Dostęp usługi do prywatnego repozytorium należy skonfigurować oddzielnie.
