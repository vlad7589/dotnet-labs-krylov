using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

class Program
{
    static List<LogEntry> _logs = new();

    static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n=== Web Server Monitoring ===");
            Console.WriteLine("1. Exit");
            Console.WriteLine("2. Load logs (concurrent)");
            Console.WriteLine("3. Load logs (sequential)");
            Console.WriteLine("4. Statistics per server");
            Console.WriteLine("5. SLA violations");
            Console.WriteLine("6. Errors by endpoint");
            Console.WriteLine("7. Check server");
            Console.WriteLine("8. Save statistics to JSON");

            int choice = ConsoleInput.ReadInt("Your choice: ", 1, 8);

            isRunning = choice switch
            {
                1 => false,
                2 => await HandleLoadAsync(concurrent: true),
                3 => await HandleLoadAsync(concurrent: false),
                4 => HandleStats(),
                5 => HandleSlaViolations(),
                6 => HandleErrorsByEndpoint(),
                7 => HandleCheckServer(),
                8 => await HandleSaveStatsAsync(),
                _ => true
            };
        }
    }


    static async Task<bool> HandleLoadAsync(bool concurrent)
    {
        Console.WriteLine("Loading...");
        var sw = Stopwatch.StartNew();
        var all = new List<LogEntry>();

        if (concurrent)
        {
            var tasks = new List<Task<List<LogEntry>>>();
            foreach (var s in LogSource.Servers)
            {
                tasks.Add(LogSource.LoadLogsAsync(s.Name, LogSource.Delays[s.Name]));
            }

            List<LogEntry>[] parts = await Task.WhenAll(tasks);
            all = parts.SelectMany(p => p).ToList();
        }
        else
        {
            foreach (var s in LogSource.Servers)
            {
                all.AddRange(await LogSource.LoadLogsAsync(s.Name, LogSource.Delays[s.Name]));
            }
        }

        sw.Stop();
        _logs = all;

        string mode = concurrent ? "Concurrent" : "Sequential";
        Console.WriteLine($"{mode} load: {_logs.Count} records, {sw.ElapsedMilliseconds} ms.");
        return true;
    }

    static bool HandleStats()
    {
        if (!HasData())
        {
            return true;
        }

        Console.WriteLine($"{"Server",-8} {"Region",-11} {"Total",6} {"INFO",5} {"WARN",5} {"ERROR",6} {"Avg ms",8} {"Max ms",8}");

        foreach (var s in BuildStats())
        {
            if (s.Total == 0)
            {
                Console.WriteLine($"{s.Server,-8} {s.Region,-11} no requests");
            }
            else
            {
                Console.WriteLine($"{s.Server,-8} {s.Region,-11} {s.Total,6} {s.Info,5} {s.Warn,5} {s.Error,6} {s.AvgMs,8} {s.MaxMs,8}");
            }
        }

        return true;
    }

    static bool HandleSlaViolations()
    {
        if (!HasData())
        {
            return true;
        }

        var violations = _logs
            .Join(LogSource.Servers,
                  l => l.Server,
                  s => s.Name,
                  (l, s) => new { l.Server, l.Time, l.Endpoint, l.ResponseMs, s.SlaMs })
            .Where(x => x.ResponseMs > x.SlaMs)
            .OrderBy(x => x.Server)
            .ThenByDescending(x => x.ResponseMs)
            .ToList();

        if (!violations.Any())
        {
            Console.WriteLine("No SLA violations.");
            return true;
        }

        foreach (var v in violations)
        {
            Console.WriteLine($"{v.Server}  {v.Time:HH:mm:ss}  {v.Endpoint,-14} {v.ResponseMs} ms (SLA {v.SlaMs} ms)");
        }

        return true;
    }

    static bool HandleErrorsByEndpoint()
    {
        if (!HasData())
        {
            return true;
        }

        string endpoint = ConsoleInput.ReadNonEmpty("Endpoint (e.g. /api/orders): ");

        var errors = _logs
            .Where(l => l.Level == "ERROR" &&
                        string.Equals(l.Endpoint, endpoint, StringComparison.OrdinalIgnoreCase))
            .OrderBy(l => l.Time)
            .Select(l => new { l.Time, l.Server, l.ResponseMs })
            .ToList();

        if (!errors.Any())
        {
            Console.WriteLine($"No errors found for {endpoint}.");
            return true;
        }

        foreach (var e in errors)
        {
            Console.WriteLine($"{e.Time:HH:mm:ss}  {e.Server}  {e.ResponseMs} ms");
        }

        return true;
    }

    static bool HandleCheckServer()
    {
        if (!HasData())
        {
            return true;
        }

        string name = ConsoleInput.ReadNonEmpty("Server name (e.g. web-01): ");
        var info = LogSource.Servers.FirstOrDefault(s =>
            string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));

        if (info is null)
        {
            Console.WriteLine("No such server in the directory.");
            return true;
        }

        var serverLogs = _logs.Where(l => l.Server == info.Name).ToList();

        if (!serverLogs.Any())
        {
            Console.WriteLine("No data to check.");
            return true;
        }

        bool allOk = serverLogs.All(l => l.ResponseMs <= info.SlaMs);
        Console.WriteLine(allOk
            ? $"All {info.Name} requests met the SLA ({info.SlaMs} ms)."
            : $"{info.Name}: some requests exceeded the SLA ({info.SlaMs} ms).");

        return true;
    }

    static async Task<bool> HandleSaveStatsAsync()
    {
        if (!HasData())
        {
            return true;
        }

        var report = new
        {
            GeneratedAt = DateTime.Now,
            TotalRecords = _logs.Count,
            Servers = BuildStats().Select(s => new
            {
                s.Server,
                s.Region,
                s.Total,
                s.Info,
                s.Warn,
                s.Error,
                s.AvgMs,
                s.MaxMs,
                Note = s.Total == 0 ? "no requests" : null
            }).ToList()
        };

        string json = JsonSerializer.Serialize(report, _jsonOptions);

        try
        {
            await File.WriteAllTextAsync("stats.json", json);
            Console.WriteLine($"Saved: {Path.GetFullPath("stats.json")}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Failed to save the report: {ex.Message}");
        }

        return true;
    }

    static List<ServerStat> BuildStats()
    {
        var query =
            from s in LogSource.Servers
            join l in _logs on s.Name equals l.Server into g
            orderby s.Name
            select new ServerStat(
                s.Name,
                s.Region,
                g.Count(),
                g.Count(x => x.Level == "INFO"),
                g.Count(x => x.Level == "WARN"),
                g.Count(x => x.Level == "ERROR"),
                g.Any() ? Math.Round(g.Average(x => x.ResponseMs), 1) : null,
                g.Any() ? g.Max(x => x.ResponseMs) : null);

        return query.ToList();
    }

    static bool HasData()
    {
        if (_logs.Count > 0)
        {
            return true;
        }

        Console.WriteLine("No data. Load the logs first (option 2 or 3).");
        return false;
    }
}