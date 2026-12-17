# Task API

Et enkelt ASP.NET Core Minimal API for oppgaver. Data lagres i minnet og forsvinner når API-et startes på nytt.

## Modell

| Felt | C#-type | Regel |
| --- | --- | --- |
| `id` | `int` | Genereres av API-et |
| `title` | `string` | Påkrevd, trimmes, 1–100 tegn |
| `description` | `string` | Påkrevd, trimmes, 1–1000 tegn |
| `isComplete` | `bool` | Status for oppgaven |
| `dueDate` | `DateTimeOffset` | Påkrevd, gyldig dato/tid |

## Kjøre

```powershell
dotnet run --project MyAPI/Modul-2-Prosjekt-Oppgave.csproj
```

API-et bruker `http://localhost:5143` fra `launchSettings.json`.

## Endepunkter

| Metode | Rute | Beskrivelse | Svar |
| --- | --- | --- | --- |
| GET | `/` | Velkomstinformasjon | 200 |
| GET | `/tasks` | Alle oppgaver; `title` og `isComplete` kan kombineres | 200, 400 |
| GET | `/tasks/{id:int}` | Hent én oppgave | 200, 404 |
| POST | `/tasks` | Opprett oppgave | 201 + Location, 400 |
| PUT | `/tasks/{id:int}` | Erstatt alle redigerbare felt | 200, 400, 404 |
| PATCH | `/tasks/{id:int}` | Oppdater 1–2 valgte felt | 200, 400, 404 |
| DELETE | `/tasks/{id:int}` | Slett oppgave | 204, 404 |

Alle 400- og 404-svar bruker:

```json
{
  "error": "Kort beskrivelse",
  "details": ["Detalj"]
}
```

## JSON-eksempler

POST og PUT:

```json
{
  "title": "Lever rapport",
  "description": "Lever rapporten til veileder",
  "isComplete": false,
  "dueDate": "2026-12-31T12:00:00Z"
}
```

PATCH:

```json
{
  "isComplete": true
}
```

## curl-eksempler

```powershell
curl.exe http://localhost:5143/
curl.exe "http://localhost:5143/tasks?title=plan&isComplete=false"
curl.exe http://localhost:5143/tasks/1

curl.exe -X POST http://localhost:5143/tasks `
  -H "Content-Type: application/json" `
  -d '{\"title\":\"Ny oppgave\",\"description\":\"Beskrivelse\",\"isComplete\":false,\"dueDate\":\"2026-12-31T12:00:00Z\"}'

curl.exe -X PUT http://localhost:5143/tasks/1 `
  -H "Content-Type: application/json" `
  -d '{\"title\":\"Oppdatert\",\"description\":\"Ny beskrivelse\",\"isComplete\":true,\"dueDate\":\"2027-01-10T12:00:00Z\"}'

curl.exe -X PATCH http://localhost:5143/tasks/1 `
  -H "Content-Type: application/json" `
  -d '{\"isComplete\":false}'

curl.exe -X DELETE http://localhost:5143/tasks/1
```

Feiltilfeller:

```powershell
curl.exe "http://localhost:5143/tasks?isComplete=kanskje"
curl.exe http://localhost:5143/tasks/9999
```

Ferdige forespørsler finnes også i `MyAPI/Modul-2-Prosjekt-Oppgave.http`.
