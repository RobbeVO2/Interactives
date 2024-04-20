using System.Diagnostics;
using System.Diagnostics.Contracts;
using IA.Domain;
using IA.Domain.Question;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IA.DAL.EF;

public class IaDbContext : DbContext
{
    public DbSet<Question> Questions { get; set; }
    public DbSet<Answer> Answers { get; set; }
    public DbSet<Flow> Flows { get; set; }
    public DbSet<Subtheme> Subthemes { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<Note> Notes { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Option> Options { get; set; }
    public DbSet<UserInfo> UserInfo { get; set; }
    

   

    public IaDbContext(DbContextOptions<IaDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Host=104.155.45.229; Database=Interactives; Username=postgres; Password=KdGpSAN1");
            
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
        
        modelBuilder.Entity<Subtheme>(st =>
        {
            st.HasKey(subthema => subthema.Id);
        });
        modelBuilder.Entity<UserInfo>(ui =>
        {
            ui.HasKey(userInfo => userInfo.Id);
        });
        
        
        
        modelBuilder.Entity<Answer>()
            .HasOne(a => a.Question)
            .WithMany(q => q.Answers)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<Question>()
            .HasOne(q => q.Subtheme)
            .WithMany(st => st.Questions)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<Option>()
            .HasOne(o => o.Question)
            .WithMany(q => q.Option)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);
        
        /*modelBuilder.Entity<Note>()
            .HasOne(n => n.Answer)
            .WithMany(a => a.Notes)
            .IsRequired(false);*/

        modelBuilder.Entity<UserInfo>(ui =>
        {
            ui.HasOne<Flow>() // Specify the navigation property type explicitly
                .WithMany(f => f.UserInfo)
                .HasForeignKey(u => u.FlowId) // Specify the foreign key property
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);
        });
        /*modelBuilder.Entity<Note>()
            .HasOne(n => n.Session)
            .WithMany(se => se.Notes)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);*/
        
        modelBuilder.Entity<Session>()
            .HasOne(se => se.Flow)
            .WithMany(f => f.Sessions)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<Flow>()
            .HasMany(st => st.Subthemes)
            .WithOne(f => f.Flow)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<Flow>()
            .HasOne(f => f.Project)
            .WithMany(p => p.Flows)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public bool CreateDatabase(bool deleteDb)
    {
        if (deleteDb) Database.EnsureDeleted();
        var isCreatedNow = Database.EnsureCreated();
        return isCreatedNow && deleteDb;
    }

}