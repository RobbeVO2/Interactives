using IA.BL;
using IA.BL.Implementation;
using IA.DAL;
using IA.DAL.EF;
using IA.Domain.Question;
using Microsoft.EntityFrameworkCore;
using UI_MVC;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.

string connectionstring = "Host=" + Environment.GetEnvironmentVariable("DB_HOST") + "; Database=" +
                          Environment.GetEnvironmentVariable("DB_DB") + "; Username=" +
                          Environment.GetEnvironmentVariable("DB_USER") + "; Password=" +
                          Environment.GetEnvironmentVariable("DB_PASS");
if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ==  "Development")
{
    builder.Services.AddDbContext<IaDbContext>(optionsBuilder => 
        optionsBuilder.UseSqlite("Data Source=LocalDB.sqlite"));
}
else
{
    Console.WriteLine(connectionstring);
    builder.Services.AddDbContext<IaDbContext>(optionsBuilder => 
        optionsBuilder.UseNpgsql(connectionstring));
}

builder.Services.AddScoped<UnitOfWork>();
builder.Services.AddScoped<IFlowRepository, FlowRepository>();
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IAnswerRepository, AnswerRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ISubThemeRepository, SubThemeRepository>();
builder.Services.AddScoped<IOptionRepository, OptionRepository>();
builder.Services.AddScoped<IUserInfoRepository, UserInfoRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<IFlowManager, FlowManager>();
builder.Services.AddScoped<IQuestionManager, QuestionManager>();
builder.Services.AddScoped<IAnswerManager, AnswerManager>();
builder.Services.AddScoped<IProjectManager, ProjectManager>();
builder.Services.AddScoped<ISubThemeManager, SubThemeManager>();
builder.Services.AddScoped<IOptionManager, OptionManager>();
builder.Services.AddScoped<IUserInfoManager, UserInfoManager>();
builder.Services.AddScoped<ISessionManager, SessionManager>();
builder.Services.AddControllersWithViews();

builder.Services.AddSignalR();

var app = builder.Build();

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);

using (IServiceScope scope = app.Services.CreateScope())
{
    IaDbContext dbContext = scope.ServiceProvider.GetRequiredService<IaDbContext>();
    dbContext.Database.EnsureDeleted();
    bool isCreated = dbContext.Database.EnsureCreated(); // Code First Flow triggeren
    if (isCreated)
    {
        DataSeeder.Seed(dbContext);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapHub<AssistanceHub>("/assistanceHub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();