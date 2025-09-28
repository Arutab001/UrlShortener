using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Avtobus1.Data;
using Avtobus1.Models;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public List<ShortUrl> Urls { get; set; } = new();

    [BindProperty]
    public string LongUrl { get; set; } = string.Empty;

    public IndexModel(AppDbContext db) => _db = db;

    public async Task OnGetAsync()
    {
        Urls = await _db.ShortUrls.OrderByDescending(u => u.CreatedAt).ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(LongUrl) || !Uri.IsWellFormedUriString(LongUrl, UriKind.Absolute))
        {
            ModelState.AddModelError("LongUrl", "Некорректный URL");
            return Page();
        }

        var entity = new ShortUrl
        {
            LongUrl = LongUrl,
            ShortCode = ShortCodeGenerator.Generate()
        };

        _db.ShortUrls.Add(entity);
        await _db.SaveChangesAsync();

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var entity = await _db.ShortUrls.FindAsync(id);
        if (entity != null)
        {
            _db.ShortUrls.Remove(entity);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }
}