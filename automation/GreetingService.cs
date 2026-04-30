namespace automation;

public sealed class GreetingService
{
    private readonly GreetingTemplateRepository _templateRepository;
    private readonly NameFormatter _nameFormatter;

    public GreetingService(GreetingTemplateRepository templateRepository, NameFormatter nameFormatter)
    {
        _templateRepository = templateRepository;
        _nameFormatter = nameFormatter;
    }

    public string CreateGreeting(string locale, string name)
    {
        var template = _templateRepository.GetTemplate(locale);
        var formattedName = _nameFormatter.Capitalize(name);
        return template.Replace("{name}", formattedName);
    }
}

public sealed class GreetingTemplateRepository
{
    private static readonly Dictionary<string, string> Templates = new(StringComparer.OrdinalIgnoreCase)
    {
        ["en"] = "Hello, {name}!",
        ["ru"] = "Привет, {name}!"
    };

    public string GetTemplate(string locale)
    {
        return Templates.TryGetValue(locale, out var template)
            ? template
            : Templates["en"];
    }
}

public sealed class NameFormatter
{
    public string Capitalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "Anonymous";
        }

        var trimmedValue = value.Trim();
        return char.ToUpperInvariant(trimmedValue[0]) + trimmedValue[1..].ToLowerInvariant();
    }
}
