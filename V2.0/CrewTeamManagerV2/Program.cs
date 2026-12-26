using CrewTeamManagerV2.Components;
using CrewTeamManagerV2.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using MudBlazor;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(); 

builder.Services.AddMudServices(config =>
    {
        config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomLeft;
    });

builder.Services.AddScoped<IPasswordHasher<CrewTeamManagerV2.Models.User>, PasswordHasher<CrewTeamManagerV2.Models.User>>();
builder.Services.AddScoped<CrewTeamManagerV2.Services.AuthenticationService>();
builder.Services.AddScoped<CrewTeamManagerV2.Services.UserSession>();
builder.Services.AddScoped<CrewTeamManagerV2.Services.TeamDataAccess>();

var connectionString = Environment.GetEnvironmentVariable("CTM_CONNECTION_STRING") ?? builder.Configuration.GetConnectionString("DefaultConnection");
// A circuit outlives many page loads, so components create a short-lived context per operation instead of sharing one
builder.Services.AddDbContextFactory<CrewTeamManagerV2.Data.CTMAppContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<CrewTeamManagerV2.Data.CTMAppContext>();
    AppInitializer.Initialize(context);
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
