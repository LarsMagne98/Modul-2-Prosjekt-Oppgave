# Task API

Et enkelt ASP.NET Core Minimal API for oppgaver. Data lagres i minnet og forsvinner når API-et startes på nytt.

## Modell

| Felt          | C#-type          | Regel                    |
| ------------- | ---------------- | ------------------------ |
| `id`          | `int`            | Genereres av API-et      |
| `title`       | `string`         | Påkrevd, trimmes         |
| `description` | `string`         | Påkrevd, trimmes         |
| `isComplete`  | `bool`           | Status for oppgaven      |
| `dueDate`     | `DateTimeOffset` | Påkrevd, gyldig dato/tid |

## Kjøre

```powershell / bash
dotnet run --project MyAPI/Modul-2-Prosjekt-Oppgave.csproj
```

API-et bruker `http://localhost:5143` fra `launchSettings.json`.

## Endepunkter

| Metode | Rute              | Beskrivelse                                           | Svar                |
| ------ | ----------------- | ----------------------------------------------------- | ------------------- |
| GET    | `/`               | Velkomstinformasjon                                   | 200                 |
| GET    | `/tasks`          | Alle oppgaver; `title` og `isComplete` kan kombineres | 200, 400            |
| GET    | `/tasks/{id:int}` | Hent én oppgave                                       | 200, 404            |
| POST   | `/tasks`          | Opprett oppgave                                       | 201 + Location, 400 |
| PUT    | `/tasks/{id:int}` | Erstatt alle redigerbare felt                         | 200, 400, 404       |
| PATCH  | `/tasks/{id:int}` | Oppdater 1–2 valgte felt                              | 200, 400, 404       |
| DELETE | `/tasks/{id:int}` | Slett oppgave                                         | 204, 404            |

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

Ferdige forespørsler finnes også i `MyAPI/Modul-2-Prosjekt-Oppgave.http`.

## CLI-klient

Start API-et først, og kjør deretter:

```powershell / bash
dotnet run --project MyCLI/MyCLI.csproj
```

CLI-en har en interaktiv meny for visning, filtrering, henting, oppretting, PUT, PATCH og sletting.
