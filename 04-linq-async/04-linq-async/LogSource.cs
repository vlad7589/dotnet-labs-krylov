static class LogSource
{
    public static readonly List<ServerInfo> Servers = new()
    {
        new("web-01", "EU-West", 300),
        new("web-02", "EU-Central", 250),
        new("web-03", "US-East", 400),
        new("web-04", "EU-West", 500),
    };

    public static readonly Dictionary<string, int> Delays = new()
    {
        ["web-01"] = 1000,
        ["web-02"] = 1500,
        ["web-03"] = 2000,
        ["web-04"] = 1200,
    };

    public static async Task<List<LogEntry>> LoadLogsAsync(string server, int delayMs)
    {
        await Task.Delay(delayMs);
        return BuildData(server);
    }

    private static List<LogEntry> BuildData(string server)
    {
        (int Ago, string Level, string Endpoint, int Ms)[] raw = server switch
        {
            "web-01" => new[]
            {
                (60, "INFO", "/api/orders", 120),
                (55, "INFO", "/api/products", 90),
                (50, "WARN", "/api/orders", 340),
                (45, "ERROR", "/api/login", 810),
                (40, "INFO", "/api/products", 150),
                (30, "ERROR", "/api/orders", 950),
                (20, "INFO", "/api/login", 200),
                (10, "WARN", "/api/products", 310),
            },
            "web-02" => new[]
            {
                (58, "INFO", "/api/login", 100),
                (53, "INFO", "/api/orders", 230),
                (48, "WARN", "/api/products", 280),
                (44, "ERROR", "/api/orders", 700),
                (39, "INFO", "/api/products", 140),
                (33, "ERROR", "/api/login", 1200),
                (25, "INFO", "/api/orders", 180),
                (15, "WARN", "/api/login", 260),
                (5, "ERROR", "/api/orders", 880),
            },
            "web-03" => new[]
            {
                (59, "INFO", "/api/products", 210),
                (52, "INFO", "/api/orders", 390),
                (47, "WARN", "/api/login", 420),
                (41, "INFO", "/api/products", 300),
                (35, "ERROR", "/api/products", 1500),
                (22, "INFO", "/api/login", 350),
                (12, "WARN", "/api/orders", 410),
                (3, "INFO", "/api/products", 190),
            },
            _ => Array.Empty<(int, string, string, int)>(),
        };

        return raw
            .Select(r => new LogEntry(server, DateTime.Now.AddMinutes(-r.Ago), r.Level, r.Endpoint, r.Ms))
            .ToList();
    }
}