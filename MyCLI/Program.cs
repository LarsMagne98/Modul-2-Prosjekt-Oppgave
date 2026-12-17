using System.Text.Json;
using Models;
using MyCLI;

using var http = new HttpClient
{
    BaseAddress = new Uri("http://localhost:5143")
};

var client = new ApiClient(http);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Task API CLI ===");
    Console.WriteLine("1. Vis alle oppgaver");
    Console.WriteLine("2. Filtrer oppgaver");
    Console.WriteLine("3. Hent oppgave etter ID");
    Console.WriteLine("4. Opprett oppgave");
    Console.WriteLine("5. Erstatt oppgave");
    Console.WriteLine("6. Oppdater status");
    Console.WriteLine("7. Slett oppgave");
    Console.WriteLine("0. Avslutt");
    Console.Write("Velg: ");

    try
    {
        switch (Console.ReadLine())
        {
            case "1":
                PrintTasks(await client.GetTasksAsync());
                break;
            case "2":
                await FilterTasksAsync(client);
                break;
            case "3":
                PrintTask(await client.GetTaskAsync(ReadId()));
                break;
            case "4":
                await CreateTaskAsync(client);
                break;
            case "5":
                await ReplaceTaskAsync(client);
                break;
            case "6":
                await PatchStatusAsync(client);
                break;
            case "7":
                await DeleteTaskAsync(client);
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Ugyldig valg.");
                break;
        }
    }
    catch (ApiClientException exception)
    {
        Console.WriteLine($"API-feil: {exception.Message}");
    }
    catch (HttpRequestException)
    {
        Console.WriteLine("Kunne ikke koble til API-et. Kjører det på localhost:5143?");
    }
    catch (TaskCanceledException)
    {
        Console.WriteLine("Forespørselen tok for lang tid.");
    }
    catch (JsonException)
    {
        Console.WriteLine("API-et returnerte ugyldig JSON.");
    }
}

static async Task FilterTasksAsync(ApiClient client)
{
    Console.Write("Tittel-filter (tom for alle): ");
    var title = Console.ReadLine()?.Trim();
    if (string.IsNullOrWhiteSpace(title))
        title = null;

    Console.Write("Status-filter true/false (tom for alle): ");
    var statusText = Console.ReadLine()?.Trim();
    bool? status = null;
    if (!string.IsNullOrWhiteSpace(statusText))
    {
        if (!bool.TryParse(statusText, out var parsed))
        {
            Console.WriteLine("Status må være true eller false.");
            return;
        }
        status = parsed;
    }

    PrintTasks(await client.GetTasksAsync(title, status));
}

static async Task CreateTaskAsync(ApiClient client)
{
    var input = ReadTaskInput();
    PrintTask(await client.CreateTaskAsync(input));
}

static async Task ReplaceTaskAsync(ApiClient client)
{
    var id = ReadId();
    var input = ReadTaskInput();
    PrintTask(await client.ReplaceTaskAsync(id, input));
}

static async Task PatchStatusAsync(ApiClient client)
{
    var id = ReadId();
    var status = ReadBool("Ny status (true/false): ");
    PrintTask(await client.PatchStatusAsync(id, status));
}

static async Task DeleteTaskAsync(ApiClient client)
{
    var id = ReadId();
    await client.DeleteTaskAsync(id);
    Console.WriteLine($"Oppgave {id} ble slettet.");
}

static TaskInput ReadTaskInput()
{
    Console.Write("Tittel: ");
    var title = Console.ReadLine()?.Trim();
    while (string.IsNullOrWhiteSpace(title))
    {
        Console.Write("Tittel kan ikke være tom: ");
        title = Console.ReadLine()?.Trim();
    }

    Console.Write("Beskrivelse: ");
    var description = Console.ReadLine()?.Trim();
    while (string.IsNullOrWhiteSpace(description))
    {
        Console.Write("Beskrivelse kan ikke være tom: ");
        description = Console.ReadLine()?.Trim();
    }

    var status = ReadBool("Fullført (true/false): ");
    Console.Write("Frist (f.eks. 2026-12-31T12:00:00Z): ");
    DateTimeOffset dueDate;
    while (!DateTimeOffset.TryParse(Console.ReadLine(), out dueDate))
    {
        Console.Write("Ugyldig dato. Prøv igjen: ");
    }

    return new TaskInput(title, description, status, dueDate);
}

static int ReadId()
{
    Console.Write("ID: ");
    int id;
    while (!int.TryParse(Console.ReadLine(), out id) || id <= 0)
    {
        Console.Write("Skriv et positivt heltall: ");
    }
    return id;
}

static bool ReadBool(string prompt)
{
    Console.Write(prompt);
    bool value;
    while (!bool.TryParse(Console.ReadLine(), out value))
    {
        Console.Write("Skriv true eller false: ");
    }
    return value;
}

static void PrintTasks(IReadOnlyList<UserTask> tasks)
{
    if (tasks.Count is 0)
    {
        Console.WriteLine("Ingen oppgaver funnet.");
        return;
    }

    foreach (var task in tasks)
        PrintTask(task);
}

static void PrintTask(UserTask task)
{
    Console.WriteLine();
    Console.WriteLine($"#{task.Id} {task.Title} [{(task.IsComplete ? "fullført" : "åpen")}]");
    Console.WriteLine($"  {task.Description}");
    Console.WriteLine($"  Frist: {task.DueDate:yyyy-MM-dd HH:mm}");
}
