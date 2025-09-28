using Microsoft.EntityFrameworkCore;
using Avtobus1.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(11, 3, 0)) // MariaDB 11.3
    ));

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();
app.Map("/{code}", async (string code, AppDbContext db, HttpContext ctx) =>
{
    var entity = await db.ShortUrls.FirstOrDefaultAsync(s => s.ShortCode == code);
    if (entity == null)
    {
        ctx.Response.StatusCode = 404;
        await ctx.Response.WriteAsync("Ссылка не найдена");
        return;
    }

    entity.Clicks++;
    await db.SaveChangesAsync();
    ctx.Response.Redirect(entity.LongUrl);
});
app.Run();
