# KH_EasterBunnyPrizeCentral

## Start

Startes med: ´docker compose up --build´ fra rooten av solution folder.

## Scalar

Programmet bruker OpenApi med Scalar som interface, denne er tilgjengelig
på (http://localhost:8080/scalar)

## Swagger

Siden oppgaven ber om swagger så er det lagt til og tilgjengelig på (http://localhost:8080/swagger)

## Tester

I katalogen Tests er det unit tester for logikken i service.

Disse kan kjøres med ´dotnet test´ eller helst med vscode sin testfunksjonalitet.

Det er også en http fil i katalogen med tester som kan kjøres mot apien når den er
oppe og kjører.
