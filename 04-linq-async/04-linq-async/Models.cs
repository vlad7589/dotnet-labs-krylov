record LogEntry(string Server, DateTime Time, string Level, string Endpoint, int ResponseMs);
record ServerInfo(string Name, string Region, int SlaMs);
record ServerStat(string Server, string Region, int Total, int Info, int Warn, int Error, double? AvgMs, int? MaxMs);