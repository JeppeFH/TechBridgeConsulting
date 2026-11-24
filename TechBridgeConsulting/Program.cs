using System.Data;
using Infrastructure;
using TechBridgeConsulting.Components;
using UseCases;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Interfaces2;
using Facade;
using Facade.Commands;
using Facade.DTO;
using Facade.Queries;
using UseCases;
using Infrastructure.Repositories;
using Infrastructure;
using UseCases;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();



/* - Tilføjet af Sandra */
// 2. DbContext til sql Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. forbind interfaces og repository
builder.Services.AddScoped<IServiceRepository, ServiceRepository>();

// 4. Registrer useCases
builder.Services.AddTransient<IAddServiceCommand, AddServiceUseCase>();
builder.Services.AddTransient<IUpdateServiceCommand, UpdateServiceUseCase>();
builder.Services.AddTransient<IGetServiceByIdQuery, GetServiceByIdUseCase>();
builder.Services.AddTransient<IGetServiceByServiceNumberQuery, GetServiceByServiceNumberUseCase>();

string connectionString = builder.Configuration.GetConnectionString("TechBridgeConsulting")
    ?? throw new InvalidOperationException("Connection string 'TechBridgeConsulting' kunne ikke findes i appsettings.");

builder.Services.AddInfrastructure(connectionString); // Registrer infrastructure 
builder.Services.AddUseCases(); // Registrer usecases

var app = builder.Build();

app.UseStaticFiles();
/* - Ovenstående tilføjet af Sandra */



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
