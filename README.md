# VokabelnVersenken

## Projektstart

Dieses Projekt verwendet Docker Compose für Frontend, Backend und Datenbank.

### Voraussetzungen

- Docker Desktop installiert und gestartet
- Docker Compose verfügbar
- Optional: Visual Studio Code oder ein anderer Editor

### Projekt öffnen

1. Öffne den Ordner `WAE-2026SS-TeamGruen-VokabelnVersenken` in Visual Studio Code.
2. Der für den Start relevante Unterordner ist `sys-src`.

### Server starten

1. Öffne ein Terminal im Ordner:

   ```powershell
   cd sys-src
   docker compose up -d --build
   ```

Sollten die Docker-Container beim ersten mal nicht starten einfach nochmal `docker compose up -d` eingeben.


2. Docker baut und startet folgende Services:
   - `frontend`: Svelte-App + nginx auf Port `8080`
   - `api`: ASP.NET-Backend
   - `db`: PostgreSQL-Datenbank
   - `adminer`: Datenbank-UI über den Frontend-Proxy

### App verwenden

- Frontend aufrufen: `http://localhost:8080`
- API-Anfragen werden automatisch über `http://localhost:8080/api` weitergeleitet
- Adminer aufrufen: `http://localhost:8080/adminer`

### Projekt stoppen

```powershell
cd sys-src
docker compose down
```

### Direktes Entwickeln am Frontend

Falls du das Frontend lokal ohne Docker starten willst:

1. Öffne ein Terminal im Ordner `sys-src\VokabelnVersenken-frontend`
2. Installiere Abhängigkeiten (falls noch nicht geschehen):

   ```powershell
   npm install
   ```

3. Starte den Vite-Entwicklungsserver:

   ```powershell
   npm run dev
   ```

4. Öffne dann den angegebenen lokalen Link im Browser (standardmäßig `http://localhost:5173` oder ähnlich).

> Hinweis: Lokale Entwicklung mit `npm run dev` nutzt das Backend nicht automatisch über den Docker-Proxy. In diesem Fall musst du das Backend separat starten und das Frontend so konfigurieren, dass es die API erreichbar macht.

### Nützliche Hinweise

- Die Frontend-App wird in Docker über nginx unter `localhost:8080` bereitgestellt.
- Die Backend-API ist intern im Docker-Netzwerk erreichbar und wird vom Frontend über `/api` weitergeleitet.
- Die Datenbank ist eine PostgreSQL-Instanz mit dem Passwort `example`.
