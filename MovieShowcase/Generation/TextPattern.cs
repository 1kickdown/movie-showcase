using System.Text.RegularExpressions;
using Bogus;


namespace MovieShowcase.Generation;

public static class TextPattern
{
    public static string Fill(string pattern, LocaleData locale, Faker faker)
    {
        var text = Regex.Replace(pattern, @"\{(\w+)\}", match =>
        {
            var key = match.Groups[1].Value;
            return key == "name" ? faker.Name.FirstName() : faker.PickRandom(locale.Words[key]);
        });

        return char.ToUpperInvariant(text[0]) + text[1..];
    }
}