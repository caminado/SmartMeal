using SmartMealClient.Options;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Xunit;

namespace SmartMealClient.Tests;

public class SmartMealOptionsValidationTests
{
    private static IList<ValidationResult> Validate(SmartMealOptions options)
    {
        var context = new ValidationContext(options);
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(options, context, results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void Options_Are_Valid_When_All_Fields_Correct()
    {
        var options = new SmartMealOptions
        {
            BaseUrl = "https://example.com/api",
            Username = "user",
            Password = "pass"
        };

        var results = Validate(options);

        Assert.Empty(results);
    }

    [Fact]
    public void Options_Invalid_When_BaseUrl_Missing()
    {
        var options = new SmartMealOptions
        {
            BaseUrl = "",
            Username = "user",
            Password = "pass"
        };

        var results = Validate(options);

        Assert.Contains(results, r => r.MemberNames.Contains(nameof(SmartMealOptions.BaseUrl)));
    }

    [Fact]
    public void Options_Invalid_When_Username_Missing()
    {
        var options = new SmartMealOptions
        {
            BaseUrl = "https://example.com/api",
            Username = "",
            Password = "pass"
        };

        var results = Validate(options);

        Assert.Contains(results, r => r.MemberNames.Contains(nameof(SmartMealOptions.Username)));
    }

    [Fact]
    public void Options_Invalid_When_Password_Missing()
    {
        var options = new SmartMealOptions
        {
            BaseUrl = "https://example.com/api",
            Username = "user",
            Password = ""
        };

        var results = Validate(options);

        Assert.Contains(results, r => r.MemberNames.Contains(nameof(SmartMealOptions.Password)));
    }

    [Fact]
    public void Options_Invalid_When_BaseUrl_Not_Url()
    {
        var options = new SmartMealOptions
        {
            BaseUrl = "not-a-url",
            Username = "user",
            Password = "pass"
        };

        var results = Validate(options);

        Assert.Contains(results, r => r.MemberNames.Contains(nameof(SmartMealOptions.BaseUrl)));
    }
}
