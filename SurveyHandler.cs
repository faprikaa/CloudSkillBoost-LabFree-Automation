using Microsoft.Playwright;

namespace csb_labfree_automation;

public class SurveyHandler
{
    IPage page;
    public SurveyHandler(IPage page)
    {
        this.page = page;
    }

    public async Task FillSurvey()
    {
        LogCourseItemQuiz("Filling Survey");
        var rand = new Random();
        string[] malePetNames = [ "Rufus", "Bear", "Dakota", "Fido",
            "Vanya", "Samuel", "Koani", "Volodya",
            "Prince", "Yiska", "Maggie", "Penny", "Saya", "Princess",
            "Abby", "Laila", "Sadie", "Olivia",
            "Starlight", "Talla" ];
        var fieldSets = await page.Locator("fieldset").AllAsync();
        var textFields = await page.Locator("textarea").AllAsync();

        foreach (var fieldSet in fieldSets)
        {
            var radioButton = fieldSet.Locator("input.mdl-radio__button");
            await radioButton.Nth(rand.Next(5)).ClickAsync();
        }

        foreach (var textField in textFields)
        {
            await textField.FillAsync(malePetNames[rand.Next(malePetNames.Length)]);
        }
        var submitButton = page.GetByRole(AriaRole.Button, new() { Name = "Submit" });
        await submitButton.ClickAsync();
    }
}