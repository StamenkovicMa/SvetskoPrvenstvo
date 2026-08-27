# Svetsko prvenstvo u košarci – Qatar 2027

Kompletirana varijanta arhitekture **A**: ASP.NET Core 8 Web API, MySQL i Redis keš. Jedna baza se koristi za aplikaciju A.1 i portal A.2. Backend je jedinstven i proširen za potrebe izveštavanja; A.1 i A.2 su **dve zasebne React + TypeScript frontend aplikacije**.

## Funkcionalnosti
- početne informacije, grupe i timovi uz keširanje (Redis)
- administracija prvenstva, grupa, timova, stadiona, utakmica, cena i **valuta za plaćanje** (dodavanje i uključivanje/isključivanje)
- kupovina jedne ili više utakmica
- 10% popusta do zadatog datuma i dodatnih 5% uz validan promo-kod
- nasumična šifra pristupa i generisani promo-kod
- konverzija EUR u odabranu valutu preko otvorenog API-ja, uz rezervne kurseve
- pretraga, izmena i otkazivanje karte; otkazana karta ostaje u istoriji
- izveštaji po utakmicama i danima, sa grafikonima (zasebna frontend aplikacija — portal)

## Struktura projekta
```
backend/            ASP.NET Core Web API (zajednički za A.1 i A.2)
frontend-app1/       A.1 — aplikacija za prvenstvo (početna, kupovina, izmena/otkazivanje, administracija)
frontend-portal/     A.2 — portal za izveštavanje (zasebna frontend aplikacija, koristi isti backend API)
sql/database.sql     šema i početni podaci
```

## Pokretanje baze
U MySQLYog-u (ili drugom klijentu) otvorite `sql/database.sql` i izvršite celu skriptu. Podrazumevano se koristi baza `SvetskoPrvenstvoUKosarci` i korisnik `root` bez lozinke. Promenite `backend/API/appsettings.json` ako je kod vas drugačije.

## Redis (cache)
Potreban je pokrenut Redis server. Najjednostavnije preko Docker-a:
```bash
docker run -d --name redis -p 6379:6379 redis:7
```
Konekcija se podešava u `backend/API/appsettings.json` pod `ConnectionStrings:Redis` (podrazumevano `localhost:6379`).

## Backend
```bash
cd backend/API
dotnet restore
dotnet run
```
Swagger: `http://localhost:5260/swagger`

## Frontend — A.1 (aplikacija za prvenstvo)
```bash
cd frontend-app1
npm install
npm start
```
Aplikacija: `http://localhost:3000`

## Frontend — A.2 (portal za izveštavanje)
```bash
cd frontend-portal
npm install
npm start
```
Portal: `http://localhost:3001` (port je fiksiran u `.env`)

Obe frontend aplikacije se povezuju na isti backend (`REACT_APP_API_URL`, podrazumevano `http://localhost:5260/api`, podesivo u `.env` svake aplikacije).

Napomena: `Database:EnsureCreated` je uključen u Development okruženju. Ako ste već izvršili SQL skriptu, to neće brisati podatke.
