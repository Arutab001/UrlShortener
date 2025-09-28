using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Avtobus1.Data;
using Avtobus1.Models;
namespace Avtobus1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UrlsController : ControllerBase
{
    private readonly AppDbContext _db;

    public UrlsController(AppDbContext db) => _db = db;

    [HttpPost("shorten")]
    public async Task<IActionResult> Shorten([FromBody] string longUrl)
    {
        if (string.IsNullOrWhiteSpace(longUrl) || !Uri.IsWellFormedUriString(longUrl, UriKind.Absolute))
            return BadRequest("Некорректный URL");

        var code = ShortCodeGenerator.Generate();

        var entity = new ShortUrl
        {
            LongUrl = longUrl,
            ShortCode = code
        };

        _db.ShortUrls.Add(entity);
        await _db.SaveChangesAsync();

        var shortUrl = $"{Request.Scheme}://{Request.Host}/{code}";
        return Ok(new { shortUrl });
    }

    [HttpGet("{code}")]
    public async Task<IActionResult> RedirectTo(string code)
    {
        var entity = await _db.ShortUrls.FirstOrDefaultAsync(s => s.ShortCode == code);
        if (entity == null) return NotFound();

        entity.Clicks++;
        await _db.SaveChangesAsync();

        return Redirect(entity.LongUrl);
    }
}