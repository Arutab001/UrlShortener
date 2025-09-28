using System;

namespace Avtobus1.Models;

public class ShortUrl
{
    public int Id { get; set; }                         
    public string LongUrl { get; set; } = null!;        
    public string ShortCode { get; set; } = null!;      
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int Clicks { get; set; } = 0;               
}