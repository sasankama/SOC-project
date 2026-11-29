var builder = WebApplication.CreateBuilder(args);

// Change AddControllers() to AddControllersWithViews()
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient("AgriConnectApi", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7283");
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Add default MVC routing so /Officer/Verifications works
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Officer}/{action=Verifications}/{id?}");

app.Run();