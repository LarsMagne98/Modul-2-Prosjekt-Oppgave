# Oppgaveplan for Task API

## Domene

API-et administrerer oppgaver. Hver oppgave har en unik numerisk `id` og følgende redigerbare felter:

| Felt          | Type                    | Validering                                    |
| ------------- | ----------------------- | --------------------------------------------- |
| `title`       | `string`                | Påkrevd, uten bare mellomrom, 1–100 tegn      |
| `description` | `string`                | Påkrevd, uten bare mellomrom, 1–1000 tegn     |
| `isComplete`  | `boolean`               | Påkrevd ved oppretting, standardverdi `false` |
| `dueDate`     | `ISO 8601 UTC-dato/tid` | Påkrevd, gyldig dato og klokkeslett           |

Tekstfelter trimmes før lagring. `id` opprettes av API-et og skal aldri kunne endres av en klient.

## Endepunkter og statuskoder

| Metode   | Rute          | Beskrivelse                          | Vellykket svar              | Feilsvar                  |
| -------- | ------------- | ------------------------------------ | --------------------------- | ------------------------- |
| `GET`    | `/`           | Enkel helse-/informasjonssjekk       | `200`                       | -                         |
| `GET`    | `/tasks`      | List oppgaver, eventuelt filtrert    | `200`                       | `400` ved ugyldige filtre |
| `GET`    | `/tasks/{id}` | Hent én oppgave                      | `200`                       | `404` hvis ID ikke finnes |
| `POST`   | `/tasks`      | Opprett oppgave                      | `201` med `Location`-header | `400` ved ugyldig input   |
| `PUT`    | `/tasks/{id}` | Full oppdatering av redigerbare felt | `200`                       | `400` eller `404`         |
| `PATCH`  | `/tasks/{id}` | Delvis oppdatering av valgte felt    | `200`                       | `400` eller `404`         |
| `DELETE` | `/tasks/{id}` | Slett oppgave                        | `204`                       | `404` hvis ID ikke finnes |

JSON-feil for `400` og `404` skal bruke samme struktur:

```json
{
  "error": "Kort beskrivelse",
  "details": ["Valideringsdetalj"]
}
```

## Filtre

`GET /tasks` støtter kombinerbare filtre:

- `title`: skriftlig søk i tittelen, case-insensitive
- `isComplete`: `true` eller `false`
- `fromDate`: inkluder oppgaver med `dueDate` på eller etter denne datoen
- `toDate`: inkluder oppgaver med `dueDate` på eller før denne datoen

Eksempler:

```text
GET /tasks?title=rapport&isComplete=false
GET /tasks?title=rapport&fromDate=2026-12-16&toDate=2026-12-31
```

Ugyldige verdier for `isComplete` eller datoer, ugyldige datoområder og negative eller ikke-numeriske ID-er returnerer `400`. `fromDate` må ikke være senere enn `toDate`.

## Request-eksempler

Opprettelse:

```json
{
  "title": "Send rapport",
  "description": "Send månedsrapporten til prosjektleder",
  "isComplete": false,
  "dueDate": "2026-12-31T12:00:00Z"
}
```

Full oppdatering:

```json
{
  "title": "Send endelig rapport",
  "description": "Send godkjent månedsrapport",
  "isComplete": true,
  "dueDate": "2026-12-20T12:00:00Z"
}
```

Delvis oppdatering:

```json
{
  "isComplete": true
}
```

## Lokalt oppsett

API-et kjører lokalt på:

- HTTP: `http://localhost:5143`
- HTTPS: `https://localhost:7008`

Fram til in-memory-repositoriet er implementert kan ikke API-rutene tas i bruk.
