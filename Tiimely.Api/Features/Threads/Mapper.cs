using System.Globalization;
using Tiimely.Api.Features.Threads.Dtos;

namespace Tiimely.Api.Features.Threads;

public static class ThreadEventMapper
{
    //Making this static, I tend to think that if a DTO mapper can't be static it shouldnt be in the mapper
    public static ThreadEventsDto ToSpecLines(IEnumerable<ThreadEvent> events, double totalSeconds)
    {
        var ordered = events
            .OrderBy(e => e.TimestampUtc)
            .ThenBy(e => e.Kind)     //will make this an enum if I get the time, but for now the ordering works as is cause C > S
            .ThenBy(e => e.ThreadId);

        var lines = ordered.Select(e =>
        {
            var ts = e.TimestampUtc.ToUniversalTime()
                     .ToString("yyyy-MM-ddTHH:mm:ssK", CultureInfo.InvariantCulture);
            return $"{ts} Thread {e.ThreadId} {e.Kind}";
        }).ToList();

        //spec doesn't seem to want decimals
        double seconds = Math.Round(totalSeconds);
        lines.Add($"Program Completed. Run time: {seconds} seconds.");

        return new ThreadEventsDto(lines.ToArray());
    }
}
