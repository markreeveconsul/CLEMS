var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSession(); // ✅ ADD THIS

var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // ✅ ADD THIS (VERY IMPORTANT)

app.MapRazorPages();

app.Run();