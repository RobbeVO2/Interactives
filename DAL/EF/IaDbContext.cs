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
    public DbSet<Note> Notes { get; set; }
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

        modelBuilder.Entity<Question>(q =>
        {
            q.HasKey(question => question.Id);
        });
        
        modelBuilder.Entity<Option>(o =>
        {
            o.HasKey(options => options.Id);
        });
        
        modelBuilder.Entity<Answer>(a =>
        {
            a.HasKey(answer => answer.Id);
        });
        
        modelBuilder.Entity<Flow>(f =>
        {
            f.HasKey(flow => flow.Id);
        });
        
        modelBuilder.Entity<Note>(n =>
        {
            n.HasKey(note => note.Id);
        });
        
        modelBuilder.Entity<Project>(p =>
        {
            p.HasKey(project => project.Id);
        });
        
        modelBuilder.Entity<Session>(se =>
        {
            se.HasKey(session => session.Id);
        });
        
        modelBuilder.Entity<Subthema>(st =>
        {
            st.HasKey(subthema => subthema.Id);
        });
        
        modelBuilder.Entity<User>(u =>
        {
            u.HasKey(user => user.Id);
        });
        
        modelBuilder.Entity<Question>()
            .HasMany(q => q.Answers)
            .WithOne(a => a.Question)
            .IsRequired(false);
        
        modelBuilder.Entity<Question>()
            .HasOne(q => q.Subthema)
            .WithMany(st => st.Questions)
            .IsRequired(false);
        
        modelBuilder.Entity<MultipleChoiceQuestion>()
            .HasMany(q => q.Choices)
            .WithOne(o => o.Question)
            .IsRequired(false);
        
        modelBuilder.Entity<Answer>()
            .HasMany(a => a.Notes)
            .WithOne(n => n.Answer)
            .IsRequired(false);
        
        modelBuilder.Entity<Answer>()
            .HasOne(a => a.User)
            .WithMany(u => u.Answers)
            .IsRequired(false);
        
        modelBuilder.Entity<Note>()
            .HasOne(n => n.Session)
            .WithMany(se => se.Notes)
            .IsRequired(false);

        //it's still weird to me that a user can only have 1 session/runthrough of a flow especially the "begeleider"
        modelBuilder.Entity<Session>()
            .HasMany(se => se.Users)
            .WithOne(u => u.Session)
            .IsRequired();
        
        modelBuilder.Entity<Session>()
            .HasOne(se => se.Flow)
            .WithMany(f => f.Sessions)
            .IsRequired();
        
        modelBuilder.Entity<Flow>()
            .HasMany(f => f.Subthemas)
            .WithOne(st => st.Flow)
            .IsRequired();
        
        modelBuilder.Entity<Flow>()
            .HasOne(f => f.Project)
            .WithMany(p => p.Flows)
            .IsRequired();
    }

    public bool CreateDatabase(bool deleteDb)
    {
        if (deleteDb) Database.EnsureDeleted();
        var isCreatedNow = Database.EnsureCreated();
        return isCreatedNow && deleteDb;
    }

}