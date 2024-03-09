using System.Diagnostics;
using System.Diagnostics.Contracts;
using IA.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IA.DAL.EF;

public class IaDbContext : DbContext
{
    public DbSet<Question> Questions { get; set; }
    public DbSet<Answer> Answers { get; set; }
    public DbSet<Flow> Flows { get; set; }
    public DbSet<Subthema> Subthemas { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Notes> Notes { get; set; }
    public DbSet<Session> Sessions { get; set; }
   

    public IaDbContext(DbContextOptions<IaDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Host=localhost; Database=InteractivesDb; Username=postgres; Password=Student_1234");
            
        }
        optionsBuilder.LogTo(logmessage => Debug.WriteLine(logmessage), LogLevel.Information);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        /*modelBuilder.Entity<Series>(s =>
        {
            modelBuilder.Entity<Series>(entity =>
            {
                entity.HasKey(s => s.Id); // Set 'Id' as the primary key for the 'Series' entity.
                entity.Property(s => s.Genres).HasConversion(
                    v => string.Join(',', v.Select(g => g.ToString())),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => Enum.Parse<Genre>(s)).ToList()
                ).IsRequired(); // This maps the List<Genre> property without creating a separate table.
            });
        });
        
        /* Series <-> Season #1#
        modelBuilder.Entity<Series>()
            .HasMany(series => series.Seasons)
            .WithOne(season => season.Series)
            .IsRequired(false);
        
        /* Contract <-> Series #1#
        modelBuilder.Entity<Contract>().Property<int>("FK_SeriesId");
        modelBuilder.Entity<Contract>()
            .HasOne(c => c.Series)
            .WithMany(s => s.StreamingPlatforms)
            .HasForeignKey("FK_SeriesId")
            .IsRequired(false);
        
        /* Contract <-> StreamingPlatform #1#
        modelBuilder.Entity<Contract>().Property<int>("FK_PlatformId");
        modelBuilder.Entity<Contract>()
            .HasOne(c => c.Platform)
            .WithMany(p => p.Series)
            .HasForeignKey("FK_PlatformId")
            .IsRequired(false);
        
        /* Contract #1#
        modelBuilder.Entity<Contract>()
            .HasKey("FK_SeriesId", "FK_PlatformId");*/
    }

    public bool CreateDatabase(bool deleteDb)
    {
        if (deleteDb) Database.EnsureDeleted();
        var isCreatedNow = Database.EnsureCreated();
        return isCreatedNow && deleteDb;
    }

}