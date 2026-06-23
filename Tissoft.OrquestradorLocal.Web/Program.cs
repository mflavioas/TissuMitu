using Tissoft.OrquestradorLocal.Web.Components;
using OrquestradorIA.Data.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configurar Settings
builder.Services.Configure<OrquestradorIA.Data.Configuration.LlmSettings>(builder.Configuration.GetSection("LlmSettings"));
builder.Services.Configure<OrquestradorIA.Data.Configuration.WorkspaceSettings>(builder.Configuration.GetSection("WorkspaceSettings"));
builder.Services.Configure<OrquestradorIA.Data.Configuration.BaGetSettings>(builder.Configuration.GetSection("BaGetSettings"));
builder.Services.Configure<OrquestradorIA.Data.Configuration.ChatModeSettings>(builder.Configuration.GetSection("ChatModeSettings"));

// Registrar Fundação de Dados do Orquestrador Local SDD
builder.Services.AddOrquestradorDataServices();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
