using NodaTime;

namespace Microsoft.EntityFrameworkCore.Query.Translations.NodaTime;

public sealed class NodaTimeTranslationValue
{
    public int Id { get; set; }
    public LocalDate Date { get; set; }
    public LocalTime Time { get; set; }
    public OffsetTime OffsetTime { get; set; }
    public LocalDateTime DateTime { get; set; }
    public Instant Instant { get; set; }
    public Period Period { get; set; } = Period.Zero;
}