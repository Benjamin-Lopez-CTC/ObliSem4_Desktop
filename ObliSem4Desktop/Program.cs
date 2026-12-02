using ObliSem4Desktop.Components;
using ObliSem4Desktop.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// URL base de la API.
var apiUrl = new Uri("https://localhost:7287/");

builder.Services.AddScoped<SesionService>();
builder.Services.AddScoped<ToastService>();
builder.Services.AddHttpClient<TaskApiService>(client => client.BaseAddress = apiUrl);
builder.Services.AddHttpClient<ProjectApiService>(client => client.BaseAddress = apiUrl);
builder.Services.AddHttpClient<SubtaskApiService>(client => client.BaseAddress = apiUrl);
builder.Services.AddHttpClient<UserApiService>(client => client.BaseAddress = apiUrl);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found");
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();