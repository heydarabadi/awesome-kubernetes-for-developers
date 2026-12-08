using System.Globalization;

var outputDirectory = Environment.GetEnvironmentVariable("REPORT_OUTPUT_DIR") ?? "./reports";
var dateText = Environment.GetEnvironmentVariable("REPORT_DATE")
               ?? DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

if (!DateOnly.TryParseExact(dateText, "yyyy-MM-dd", CultureInfo.InvariantCulture,
        DateTimeStyles.None, out var reportDate))
{
    Console.Error.WriteLine("REPORT_DATE must use yyyy-MM-dd.");
    return 2;
}

Directory.CreateDirectory(outputDirectory);
var path = Path.Combine(outputDirectory,
    $"report-{reportDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}.txt");

try
{
    await using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
    await using var writer = new StreamWriter(file);
    await writer.WriteLineAsync($"Report for {reportDate:yyyy-MM-dd}");
    await writer.WriteLineAsync($"Generated at {DateTime.UtcNow:O}");
    Console.WriteLine($"Created {path}");
    return 0;
}
catch (IOException) when (File.Exists(path))
{
    Console.WriteLine($"Already exists: {path}; no duplicate report created.");
    return 0;
}
