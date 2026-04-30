using automation;

namespace automation.IntegrationTests;

public class GreetingFlowIntegrationTests
{
    [Theory]
    [InlineData("ru", "миР", "Привет, Мир!")]
    [InlineData("en", "aLIce", "Hello, Alice!")]
    [InlineData("de", "bob", "Hello, Bob!")]
    public void CreateGreeting_UsesRepositoryAndFormatter(string locale, string name, string expected)
    {
        var repository = new GreetingTemplateRepository();
        var formatter = new NameFormatter();
        var service = new GreetingService(repository, formatter);

        var result = service.CreateGreeting(locale, name);

        Assert.Equal(expected, result);
    }
}