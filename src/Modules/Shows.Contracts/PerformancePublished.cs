namespace Shows.Contracts;

public sealed record PerformancePublished(Guid PerformanceId, DateTimeOffset Start, int Rows, int SeatsPerRow);
