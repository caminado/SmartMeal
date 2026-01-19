using System.ComponentModel.DataAnnotations;

namespace SmartMealClient.Options;

public class SmartMealOptions
{
    public const string SectionName = "SmartMeal";

    [Required]
    [Url]
    public string BaseUrl { get; set; } = string.Empty;

    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
