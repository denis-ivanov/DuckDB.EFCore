namespace Microsoft.EntityFrameworkCore.Query.Translations.NodaTime;

public sealed class NodaTimeTranslationContext(DbContextOptions<NodaTimeTranslationContext> options) : DbContext(options)
{
    public DbSet<NodaTimeTranslationValue> Values => Set<NodaTimeTranslationValue>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NodaTimeTranslationValue>(entity =>
        {
            entity.ToTable("NodaTimeTranslations");
            entity.HasKey(value => value.Id);
            entity.Property(value => value.Date).HasColumnType("DATE");
            entity.Property(value => value.Time).HasColumnType("TIME");
            entity.Property(value => value.OffsetTime).HasColumnType("TIMETZ");
            entity.Property(value => value.DateTime).HasColumnType("TIMESTAMP_NS");
            entity.Property(value => value.Instant).HasColumnType("TIMESTAMPTZ");
            entity.Property(value => value.Period).HasColumnType("INTERVAL");
        });
    }
}