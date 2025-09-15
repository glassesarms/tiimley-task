using System.Globalization;

namespace Tiimely.Api.Features.Threads;

public interface ICsvProvider
{
    Task<Stream> OpenAsync(CancellationToken ct);
}

public class FileCsvProvider(string path) : ICsvProvider
{
    public Task<Stream> OpenAsync(CancellationToken ct)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"CSV not found at {path}");
        Stream stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Task.FromResult(stream);
    }
}

public static class CsvParser
{
    public static RunSpec Parse(Stream csvStream)
    {
        using StreamReader streamReader = new StreamReader(csvStream);
        List<WorkItem> items = new List<WorkItem>();
        string? line; int lineNo = 0;

        while ((line = streamReader.ReadLine()) is not null)
        {
            //csv reader, would like to use a library 
            // and be able to pass an expected object for full validation
            // but in the interest of time I'll just read line by line
            lineNo++;
            if (string.IsNullOrWhiteSpace(line)) continue;

            string[] parts = line.Split(',', StringSplitOptions.TrimEntries);
            if (parts.Length < 2 || parts.Length > 3)
                throw new FormatException($"Bad CSV at line {lineNo}. Expect: id,seconds[,blocksOn]");

            string id = parts[0];
            if (!int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var secs) || secs < 0)
                throw new FormatException($"Bad seconds at line {lineNo}");

            string? blocks = parts.Length == 3 && !string.IsNullOrWhiteSpace(parts[2]) ? parts[2] : null;
            items.Add(new WorkItem(id, secs, blocks));
        }

        return new RunSpec(items);
    }
}
