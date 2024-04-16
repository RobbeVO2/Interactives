using System.Security.Claims;
using IA.BL;
using IA.BL.Implementation;
using IA.DAL;
using IA.DAL.EF;
using IA.Domain;
using IA.Domain.Question;
using IA.UI_MVC;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add services to the container.
builder.Services.AddDbContext<IaDbContext>(optionsBuilder =>
    optionsBuilder.UseNpgsql("Host=localhost; Database=Interactives; Username=postgres; Password=Student_1234"));
builder.Services.AddScoped<UnitOfWork>();
builder.Services.AddScoped<IFlowRepository, FlowRepository>();
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IAnswerRepository, AnswerRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ISubThemeRepository, SubThemeRepository>();
builder.Services.AddScoped<IOptionRepository, OptionRepository>();
builder.Services.AddScoped<IUserInfoRepository, UserInfoRepository>();
builder.Services.AddScoped<IFlowManager, FlowManager>();
builder.Services.AddScoped<IQuestionManager, QuestionManager>();
builder.Services.AddScoped<IAnswerManager, AnswerManager>();
builder.Services.AddScoped<IProjectManager, ProjectManager>();
builder.Services.AddScoped<ISubThemeManager, SubThemeManager>();
builder.Services.AddScoped<IOptionManager, OptionManager>();
builder.Services.AddScoped<IUserInfoManager, UserInfoManager>();
builder.Services.AddScoped<IRoleManager, RoleManager>();
builder.Services.AddControllersWithViews();
//builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
//  .AddRoles<IdentityRole>()
//.AddEntityFrameworkStores<IaDbContext>();
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        //options.SignIn.RequireConfirmedRole = true;
    }).AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<IaDbContext>();


var app = builder.Build();

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);

using (IServiceScope scope = app.Services.CreateScope())
{
    IaDbContext dbContext = scope.ServiceProvider.GetRequiredService<IaDbContext>();
    dbContext.Database.EnsureDeleted();
    bool isCreated = dbContext.Database.EnsureCreated(); // Code First Flow triggeren
    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<IdentityUser>>();
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();
    SeedIdentity(userManager, roleManager);
    if (isCreated)
    {
        DataSeeder.Seed(dbContext);
    }
}

async Task SeedRoles(IRoleManager roleManager)
{
    await roleManager.CreateRolesAsync();
}

void SeedIdentity(UserManager<IdentityUser> userManager,
    RoleManager<IdentityRole> roleManager)
{
    var userRole = new IdentityRole
    {
        Name = CustomIdentityConstants.UserRole
    };
    roleManager.CreateAsync(userRole).Wait();
    var adminRole = new IdentityRole
    {
        Name = CustomIdentityConstants.AdminRole
    };
    roleManager.CreateAsync(adminRole).Wait();

    var jens = new IdentityUser
    {
        Email = "jens.mertens.2@student.kdg.be",
        UserName = "jens.mertens.2@student.kdg.be",
        EmailConfirmed = true,
    };
    userManager.CreateAsync(jens, "Password1!").Wait();
    userManager.AddToRoleAsync(jens, CustomIdentityConstants.AdminRole);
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

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();