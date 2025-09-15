namespace Tiimely.Api.Features.Threads;

public record ThreadEvent(DateTimeOffset TimestampUtc, string ThreadId, string Kind);