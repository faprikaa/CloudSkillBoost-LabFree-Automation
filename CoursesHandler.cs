using Microsoft.Playwright;

namespace csb_labfree_automation;

public class CoursesHandler(IPage page, QuizSolver quizSolver)
{
    private string courseId;
    
    public async Task HandleCoursesAsync()
    {
        Console.WriteLine();
        var currentUrl = page.Url;
        courseId = currentUrl.Split("/").Last();
        var courseTitle = await page.Locator("h2.ql-title-medium").InnerTextAsync();
        
        var subCourseCollapsibles = page.Locator("ql-collapsible.module");
        var subCoursesCount = await subCourseCollapsibles.CountAsync();
        LogCourse($"Processing Course {courseId}: {courseTitle} with {subCoursesCount} Sub Courses");
        
        var lastSubCourseCollapsible = subCourseCollapsibles.Last;
        var lastSubCourseLastCourseItem = lastSubCourseCollapsible.Locator("[data-analytics-category='Course']");
        bool isCourseDone = await lastSubCourseLastCourseItem.Last.Locator("ql-icon.status.complete").CountAsync() > 0;
        if (isCourseDone)
        {
            LogCourse($"Skipping Course {courseId}: {courseTitle} Cause its Done");
            return;

        }
        
        for (var i = 0; i < subCoursesCount; i++)
        {
            var subCourseCollapsible = subCourseCollapsibles.Nth(i);
            IReadOnlyList<ILocator> courseItems = await subCourseCollapsible.Locator("[data-analytics-category='Course']").AllAsync();
            
            await SubCoursesHandler(courseItems, subCourseCollapsible );
        }
        LogCourse($"Done Processing Course {courseId}: {courseTitle}");

    }

    private async Task SubCoursesHandler(IReadOnlyList<ILocator> courseItems, ILocator collapsible)
    {
        var label = await collapsible.Locator("h2.ql-label-large").InnerTextAsync();
        var courseItemsCount = courseItems.Count;
        if (courseItemsCount == 0)
        {
            LogSubCourse($"No courses found in element {label}");
            return;
        }

        LogSubCourse($"Sub Course {label} with {courseItemsCount} courses");
        
        for (var j=0; j < courseItemsCount; j++)
        {
            var courseItem = courseItems[j];
            var courseItemHrefUrl = await courseItem.GetAttributeAsync("href");
            var courseItemId = courseItemHrefUrl?.Split("/").Last() ?? "-";
            var innerText = await courseItem.Locator("div.activity-title").InnerTextAsync();
            var title = innerText.Split("\n")[1];
            
            if (await courseItem.Locator("ql-icon.status.complete").CountAsync() > 0)
            {
                LogCourseItem($"Course Item {courseItemId}: {title}, status Done✅");
                continue;
            }
            
            var markAsCompleteButton =  page.GetByRole(AriaRole.Button, new() { Name = "Mark as completed" });
            if (title == "Course Badge")
            {
                continue;
            }
            if (await markAsCompleteButton.CountAsync() > 0 && title != "Course Survey" )
            {
                LogCourseItem($"Course Item {courseItemId}: {title}, status Not Done ❌. Processing with method: Click Mark as complete ");
                await markAsCompleteButton.ClickAsync();
                await page.WaitForTimeoutAsync(1000); 
                await page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            }
            else
            {
                LogCourseItem($"Course Item {courseItemId}: {title}, status Not Done ❌. Processing with method: Click Course Item ");
                await courseItem.ClickAsync();
                await page.WaitForTimeoutAsync(1000);
                await page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            }

            if (title == "Course Survey")
            {
                SurveyHandler surveyHandler = new SurveyHandler(page);
                await surveyHandler.FillSurvey();
                LogCourseItemQuiz($"Survey {courseId} Filled!");
            } else if (title.Contains("Quiz"))
            {
                await SolveQuiz(title);
            }



        }
    }

    private async Task SolveQuiz(string title)
    {
        var tries = 1;
        var maxTries = 3;
        var currentUrl = page.Url;
        var newPage = page;
        while (tries <= maxTries)
        {
            LogCourseItemQuiz($"Tries {tries} of {maxTries} Solving {title}.");
            try
            {
                await quizSolver.SolveQuiz(newPage);
                break;
            }
            catch (Exception e)
            {
                if (!e.Message.Contains("retake"))
                {
                    throw;
                }

                Console.WriteLine(e);
                if (tries > 1) await newPage.CloseAsync();
                var browserContext = await page.Context.Browser.NewContextAsync();
                newPage = await browserContext.NewPageAsync();
                await newPage.GotoAsync(currentUrl);

            }

            tries++;
        }
    }
    
    private async Task ExpandCollapsible(ILocator collapsible)
    {
        for (var i = 0; i < 2; i++)
        {
            var expandedAttr = await collapsible.GetAttributeAsync("expanded");
            bool isExpanded = !string.IsNullOrEmpty(expandedAttr);
            if (!isExpanded)
            {
                await collapsible.ClickAsync();
            }
            else
            {
                break;
            }
        }
        
    }
}