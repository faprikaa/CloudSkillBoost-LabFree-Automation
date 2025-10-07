using System.Text.Json;
using Microsoft.Playwright;

namespace csb_labfree_automation;

public class CookieHelper
{
    private static List<Cookie> ParseCookies(string cookiesJson)
    {
        var items = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(cookiesJson)!;
    
        var cookieList = new List<Cookie>();
        foreach (var i in items)
        {
            var cookie = new Cookie
            {
                Name = i["name"].ToString(),
                Value = i["value"].ToString(),
                Domain = i["domain"].ToString(),
                Path = i.ContainsKey("path") ? i["path"].ToString() : "/"
            
            };
            cookieList.Add(cookie);
        }
        return cookieList; 
    
    }
    
    public static async Task LoginWithCookies(IPage page, string cookieList)
    {
        var cookies = ParseCookies(cookieList);
        var context = page.Context;
        await context.AddCookiesAsync(cookies);
        await page.WaitForTimeoutAsync(1000);
        await page.GotoAsync("https://www.cloudskillsboost.google/");
        await page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

        var nameIcon = page.Locator("#my_account");
        var isLoggedIn = await nameIcon.CountAsync() > 0;
        if (isLoggedIn)
        {
            await nameIcon.ClickAsync();
            var nameLocator = page.Locator("div.learner-profile-account-menu__metadata").Locator("h4.ql-title-large");
            var name = await nameLocator.InnerTextAsync();
            LogResult($"Login with Cookies successfully as {name}", true);
        }
        else
        {
            LogResult("Failed to login with cookies", false);
        }
    }
    
    private static string ReadCookiesFile(string cookiesFilePath)
    {
        return File.ReadAllText(cookiesFilePath);
    }
        
}