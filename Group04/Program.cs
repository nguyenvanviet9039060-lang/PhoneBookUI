var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles(); // tự load index.html
app.UseStaticFiles();  // cho phép wwwroot

app.Run();
