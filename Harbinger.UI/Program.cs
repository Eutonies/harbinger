
using Harbinger.Infrastructure.WLED.Clients;
using Harbinger.Infrastructure.WLED.Configuration;
using Harbinger.UI;
using Harbinger.UI.Services;

var builder = WebApplication.CreateBuilder(args);



/// DELETE START
var config = HarbingerWLEDConfiguration.Bind(builder.Configuration);
foreach (var en in builder.Configuration.AsEnumerable())
    Console.WriteLine($"{en.Key}:{en.Value}");

var clicli = new HarbingerWebsocketClient(config);
await clicli.Init();


await Task.Delay(1_000_000);

/// DELETE END


// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddHarbingerFonts();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
