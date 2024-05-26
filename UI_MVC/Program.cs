using System.Globalization;
using IA.BL;
using IA.BL.Implementation;
using IA.DAL;
using IA.DAL.EF;
using IA.Domain.Question;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using NuGet.Common;
using UI_MVC;
using StackExchange.Redis;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using UI_MVC.Services;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("IaDbContextConnection") ??
                       throw new InvalidOperationException("Connection string 'IaDbContextConnection' not found.");
var supportedCultures = new[]
{
    new CultureInfo("nl"),
    new CultureInfo("en"),
    new CultureInfo("fr"),
};

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("nl");
    options.SupportedUICultures = supportedCultures;
    options.SupportedCultures = supportedCultures;
    options.FallBackToParentCultures = true;
    options.FallBackToParentUICultures = true;
    options.RequestCultureProviders = new List<IRequestCultureProvider>
    {
        new CookieRequestCultureProvider(),
        new AcceptLanguageHeaderRequestCultureProvider()
    };
});

string connectionstring = "Host=" + Environment.GetEnvironmentVariable("DB_HOST") + "; Database=" +
                          Environment.GetEnvironmentVariable("DB_DB") + "; Username=" +
                          Environment.GetEnvironmentVariable("DB_USER") + "; Password=" +
                          Environment.GetEnvironmentVariable("DB_PASS");
if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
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

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddScoped<UnitOfWork>();
builder.Services.AddScoped<IFlowRepository, FlowRepository>();
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IAnswerRepository, AnswerRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ISubThemeRepository, SubThemeRepository>();
builder.Services.AddScoped<IOptionRepository, OptionRepository>();
builder.Services.AddScoped<IUserInfoRepository, UserInfoRepository>();
builder.Services.AddScoped<IParticipantRepository, ParticipantRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<ICompanyManager, CompanyManager>();
builder.Services.AddScoped<IEmployeeManager, EmployeeManager>();
builder.Services.AddScoped<IFlowManager, FlowManager>();
builder.Services.AddScoped<IQuestionManager, QuestionManager>();
builder.Services.AddScoped<IAnswerManager, AnswerManager>();
builder.Services.AddScoped<IProjectManager, ProjectManager>();
builder.Services.AddScoped<ISubThemeManager, SubThemeManager>();
builder.Services.AddScoped<IOptionManager, OptionManager>();
builder.Services.AddScoped<IUserInfoManager, UserInfoManager>();
builder.Services.AddScoped<ISessionManager, SessionManager>();
builder.Services.AddScoped<IParticipantManager, ParticipantManager>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<INoteManager, NoteManager>();
builder.Services.AddScoped<INoteRepository, NoteRepository>();
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddTransient<CloudStorageService>();
builder.Services.AddScoped<IForumManager, ForumManager>();
builder.Services.AddScoped<IForumRepository, ForumRepository>();

builder.Services
    .AddControllersWithViews()
    .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
    .AddDataAnnotationsLocalization();

string REDISCONNECT = Environment.GetEnvironmentVariable("REDISCONNECT");
if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
{
    builder.Services.AddSignalR();
}
else
{
    // string REDISCONNECT = "localhost:6379";
    var redis = ConnectionMultiplexer.Connect(REDISCONNECT);
    builder.Services
        .AddDataProtection()
        .PersistKeysToStackExchangeRedis(redis, "DataProtectionKeys");
    builder.Services.AddSignalR().AddStackExchangeRedis(REDISCONNECT, options =>
    {
        options.Configuration.ChannelPrefix = "SignalR";
        options.Configuration.KeepAlive = 10;

        // options.Configuration.AbortOnConnectFail = false;
        // options.Configuration.KeepAlive = 10;
    });
}


builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedEmail = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<IaDbContext>();

builder.Services.AddRazorPages();

builder.Services.AddTransient<IEmailSender, EmailSender>();
builder.Services.Configure<AuthMessageSenderOptions>(options =>
{
    builder.Configuration.Bind(options);

    // Override SendGridKey if the environment variable is set
    var sendGridKeyFromEnv = Environment.GetEnvironmentVariable("SENDGRID_API_KEY");
    if (!string.IsNullOrEmpty(sendGridKeyFromEnv))
    {
        options.SendGridKey = sendGridKeyFromEnv;
    }
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin += context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = 401;
        }

        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied += context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = 403;
        }

        return Task.CompletedTask;
    };
});
if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") != "Development")
{
    var redisConfigurationOptions = ConfigurationOptions.Parse(REDISCONNECT);


    builder.Services.AddStackExchangeRedisCache(redisCacheConfig =>
    {
        redisCacheConfig.ConfigurationOptions = redisConfigurationOptions;
        redisConfigurationOptions.ChannelPrefix = new RedisChannel("session", RedisChannel.PatternMode.Auto);
    });

    builder.Services.AddSession(options =>
    {
        options.Cookie.Name = "phygital";
        options.IdleTimeout = TimeSpan.FromMinutes(60 * 24);
    });
}


var app = builder.Build();
if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") != "Development")
{
    app.UseSession();
}

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);

using (IServiceScope scope = app.Services.CreateScope())
{
    IaDbContext dbContext = scope.ServiceProvider.GetRequiredService<IaDbContext>();
    if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
    {
        dbContext.Database.EnsureDeleted();
    }

    bool isCreated = dbContext.Database.EnsureCreated();
    if (isCreated)
    {
        UserManager<IdentityUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        RoleManager<IdentityRole> roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        IdentitySeeding(userManager, roleManager);
        DataSeeder.Seed(dbContext);
    }
}

void IdentitySeeding(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
{
    var beheerderRole = "beheerder";
    var begeleiderRole = "begeleider";
    var algBeheerderRole = "algemeenBeheerder";
    var userRole = "user";
    roleManager.CreateAsync(new IdentityRole(beheerderRole)).Wait();
    roleManager.CreateAsync(new IdentityRole(begeleiderRole)).Wait();
    roleManager.CreateAsync(new IdentityRole(algBeheerderRole)).Wait();
    roleManager.CreateAsync(new IdentityRole(userRole)).Wait();

    var beheerder = new IdentityUser("beheerder.phygital@interactives.be")
    {
        Id = "beheerderId",
        Email = "beheerder.phygital@interactives.be",
        EmailConfirmed = true
    };
    userManager.CreateAsync(beheerder, "Beheerder1!").Wait();
    userManager.AddToRoleAsync(beheerder, beheerderRole).Wait();

    var bob = new IdentityUser("bob.thebuilder@kdg.be")
    {
        Id = "bobId",
        Email = "bob.thebuilder@kdg.be",
        EmailConfirmed = true
    };
    userManager.CreateAsync(bob, "BobTheBuilder1!").Wait();
    userManager.AddToRoleAsync(bob, beheerderRole).Wait();

    var begeleider = new IdentityUser("begeleider.phygital@interactives.be")
    {
        Id = "begeleiderId",
        Email = "begeleider.phygital@interactives.be",
        EmailConfirmed = true
    };
    userManager.CreateAsync(begeleider, "Begeleider1!").Wait();
    userManager.AddToRoleAsync(begeleider, begeleiderRole).Wait();

    var bert = new IdentityUser("bert.muppet@kdg.be")
    {
        Id = "bertId",
        Email = "bert.muppet@kdg.be",
        EmailConfirmed = true
    };
    userManager.CreateAsync(bert, "Bert1!").Wait();
    userManager.AddToRoleAsync(bert, begeleiderRole).Wait();

    var algBeheerder = new IdentityUser("algemeenBeheerder.phygital@interactives.be")
    {
        Id = "algBeheerderId",
        Email = "algemeenBeheerder.phygital@interactives.be",
        EmailConfirmed = true
    };
    userManager.CreateAsync(algBeheerder, "AlgBeheerder1!").Wait();
    userManager.AddToRoleAsync(algBeheerder, algBeheerderRole).Wait();

    var user = new IdentityUser("user.phygital@interactives.be")
    {
        Id = "userId",
        Email = "user.phygital@interactives.be",
        EmailConfirmed = true
    };
    userManager.CreateAsync(user, "User1!").Wait();
    userManager.AddToRoleAsync(user, userRole).Wait();

    var berent = new IdentityUser("berent.brokkepap@kdg.be")
    {
        Id = "berentId",
        Email = "berent.brokkepap@kdg.be",
        EmailConfirmed = true
    };
    userManager.CreateAsync(berent, "Berent1!").Wait();
    userManager.AddToRoleAsync(berent, userRole).Wait();

    var robbe = new IdentityUser("Robbe@KVMechelen.be")
    {
        Id = "robbeId",
        Email = "Robbe@KVMechelen.be",
        EmailConfirmed = true
    };
    userManager.CreateAsync(robbe, "Robbe1!").Wait();
    userManager.AddToRoleAsync(robbe, begeleiderRole).Wait();

    var jens = new IdentityUser("Jens@kdg.be")
    {
        Id = "jensId",
        Email = "Jens@kdg.be",
        EmailConfirmed = true
    };
    userManager.CreateAsync(jens, "Jens1!").Wait();
    userManager.AddToRoleAsync(jens, beheerderRole).Wait();

    var echteRobbe = new IdentityUser("van.osselaer.robbe@hotmail.com")
    {
        Id = "echteRobbeId",
        Email = "van.osselaer.robbe@hotmail.com",
        EmailConfirmed = true
    };
    userManager.CreateAsync(echteRobbe, "Robbe371!").Wait();
    userManager.AddToRoleAsync(echteRobbe, beheerderRole).Wait();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseMigrationsEndPoint();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

var requestLocalizationOptions = app.Services.GetService<IOptions<RequestLocalizationOptions>>()?.Value;

if (requestLocalizationOptions != null)
{
    app.UseRequestLocalization(requestLocalizationOptions);
}

app.MapRazorPages();

app.MapHub<AssistanceHub>("/assistanceHub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();