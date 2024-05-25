using System.Diagnostics;
using System.Diagnostics.Contracts;
using IA.Domain;
using IA.Domain.Question;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IA.DAL.EF;

public class IaDbContext : IdentityDbContext<IdentityUser>
{
    public DbSet<Question> Questions { get; set; }
    public DbSet<Answer> Answers { get; set; }
    public DbSet<Flow> Flows { get; set; }
    public DbSet<Subtheme> Subthemes { get; set; }
    public DbSet<Project> Projects { get; set; }
    
    public DbSet<Note> Notes { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Option> Options { get; set; }
    public DbSet<Participant> Participants { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<ForumQuestion> ForumQuestions { get; set; }
    public DbSet<ForumAnswer> ForumAnswers { get; set; }
   

    public IaDbContext(DbContextOptions<IaDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        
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
            st.HasKey(subTheme => subTheme.Id);
        });
        modelBuilder.Entity<Participant>(pa =>
        {
            pa.HasKey(participant => participant.Id);
        });
        modelBuilder.Entity<ForumQuestion>(fq =>
        {
            fq.HasKey(forumQuestion => forumQuestion.Id);
            fq.HasMany(forumQuestion => forumQuestion.ForumAnswers)
                .WithOne(forumAnswer => forumAnswer.ForumQuestion)
                .HasForeignKey(forumAnswer => forumAnswer.ForumQuestionId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        modelBuilder.Entity<ForumAnswer>(fa =>
        {
            fa.HasKey(forumAnswer => forumAnswer.Id);
            fa.HasMany(forumAnswer => forumAnswer.ForumAnswers)
                .WithOne(forumAnswer => forumAnswer.ParentForumAnswer)
                .OnDelete(DeleteBehavior.Cascade);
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

        modelBuilder.Entity<Participant>(pa =>
        {
            pa.HasOne<Flow>()
                .WithMany(f => f.Participants)
                .HasForeignKey(p => p.FlowId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Participant>(pa =>
        {
            pa.OwnsOne(p => p.UserInfo)
                .WithOwner(ui => ui.Participant);
        });
        
        modelBuilder.Entity<Note>()
            .HasOne(n => n.Session)
            .WithMany(se => se.Notes)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        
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

        modelBuilder.Entity<Project>()
            .HasOne(p => p.OwnerCompany)
            .WithMany(c => c.Projects)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Company)
            .WithMany(c => c.Employees)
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