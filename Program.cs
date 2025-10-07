global using static csb_labfree_automation.utils.CourseLogger;
using System.ClientModel;
using AngleSharp.Common;
using Microsoft.Playwright;
using csb_labfree_automation;
using OpenAI;
using OpenAI.Chat;
using Microsoft.Extensions.Configuration;

// Load appsettings.json
var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();

var cookies = config["App:Cookies"] ?? throw new Exception("App:CookiesFile not found in appsettings.json");
var courseLinks = config.GetSection("App:CoursesLink").Get<string[]>() ?? throw new Exception("App:CoursesLink not found in appsettings.json");
var openAiKey = config["App:OpenAI:ApiKey"] ?? throw new Exception("App:OpenAI:ApiKey not found in appsettings.json");
var baseUrl = config["App:OpenAI:BaseUrl"] ?? "https://openrouter.ai/api/v1";
var modelName = config["App:OpenAI:ModelName"] ?? "z-ai/glm-4.5-air:free";

Console.OutputEncoding = System.Text.Encoding.UTF8;
#pragma warning disable OPENAI001
var client = new ChatClient(
    model: modelName,
    credential: new ApiKeyCredential(openAiKey),
    options: new OpenAIClientOptions
    { 
        Endpoint = new Uri(baseUrl)
    }
);
QuizSolver quizSolver = new QuizSolver(client);
#pragma warning restore OPENAI001

using var playwright = await Playwright.CreateAsync();
await using var browser = await playwright.Chromium.LaunchAsync(new()
{
    Headless = false, SlowMo = 500
});
var page = await browser.NewPageAsync();
await CookieHelper.LoginWithCookies(page, cookies);

foreach (var link in courseLinks)
{
    await page.GotoAsync(link);
    await page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    CoursesHandler coursesHandler = new CoursesHandler(page, quizSolver);
    try
    {
        await coursesHandler.HandleCoursesAsync();
    }
    catch (Exception e)
    {
        Console.WriteLine(e);
        Console.WriteLine();
        LogError("Exception occured. Press any key to close application...");
        Console.ReadKey();
        throw;
    }
}

LogResult("Done");
Console.ReadKey();
