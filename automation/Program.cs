using automation;

var templateRepository = new GreetingTemplateRepository();
var formatter = new NameFormatter();
var greetingService = new GreetingService(templateRepository, formatter);

Console.WriteLine(greetingService.CreateGreeting("ru", "мир"));