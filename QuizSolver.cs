using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using csb_labfree_automation.Modles;
using Microsoft.Playwright;
using OpenAI;
using OpenAI.Chat;
using OpenAI.Responses;
#pragma warning disable OPENAI001


namespace csb_labfree_automation;

public class QuizSolver
{
    ChatClient client;
    int tries = 0;
    int maxTries = 3;
    private IPage _page;
    public QuizSolver(ChatClient client) 
    {
        this.client = client;
    }

    
    public async Task SolveQuiz(IPage page)
    {
        if (_page == page) _page = page;
        tries++;
        
        
        var startQuizButton = page.Locator("a.start-button.button.button--positive");
        
        var isTimerQuiz = await startQuizButton.CountAsync() > 0;
        if (isTimerQuiz) await startQuizButton.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await page.WaitForTimeoutAsync(2000); 
        
        var retakeButton = page.GetByRole(AriaRole.Button, new() { Name = "Retake" });
        var isTakenBefore = await retakeButton.CountAsync() > 0;
        if (isTakenBefore)
        {
            await retakeButton.ClickAsync();
        }
        
        var quizItems = await page.Locator("ql-quiz-item").AllAsync();
        var quizItemsCount = quizItems.Count;
        LogCourseItemQuiz($"Quiz Items: {quizItemsCount}");
        var listQuizQuestions = new List<QuizQuestion>();
        foreach (var quizItem in quizItems)
        {   
            var question = quizItem.Locator("ql-item-stem").First;
            var radioAnswers = await quizItem.Locator("div.option").AllInnerTextsAsync();
            var checkboxAnswers = await quizItem.Locator("ql-checkbox.option").AllInnerTextsAsync();
            var questionText = await question.InnerTextAsync();
            IReadOnlyList<string> answers;
            if (checkboxAnswers.Count > 0)
            {
                questionText = questionText + " (Choose more than one answer)";
                answers = checkboxAnswers;
            }
            else
            {
                questionText = questionText + " (Choose one answer)";
                answers = radioAnswers;
            }
            
            var quizAnswers = answers.Select(a => new QuizAnswer(a)).ToList();
            QuizQuestion quizQuestion = new QuizQuestion(questionText, quizAnswers);
            listQuizQuestions.Add(quizQuestion);
        }

        var quizResponses = await AskChatGpt(listQuizQuestions);
        LogCourseItemQuiz("Answering Quiz");
        var j = 0;
        foreach (var quizItem in quizItems)
        {   
            QuizResponse asnwerResponse = quizResponses[j];
            var selectedOptions = asnwerResponse.SelectedOption.Split(",");
            Console.WriteLine(string.Join(", ", selectedOptions));
            if (selectedOptions.Length > 1)
            {
                var checkboxes = quizItem.Locator("ql-checkbox.option");
                Console.WriteLine(await checkboxes.CountAsync());
                foreach (var selectedOption in selectedOptions)
                {
                    var answerIndex = int.Parse(selectedOption) - 1;
                    var checkbox = checkboxes.Nth(answerIndex);
                    var inputCheckbox = checkbox.Locator("input");
                    Console.WriteLine($"No {j+1} Checkbox index: {answerIndex}, text: {await checkbox.InnerTextAsync()}");
                    await inputCheckbox.ClickAsync();
                    await inputCheckbox.CheckAsync();
                    await page.WaitForTimeoutAsync(1000);
                }
            }
            else
            {
                var options = quizItem.Locator("div.option");
                var option = options.Nth(int.Parse(selectedOptions[0]) - 1);
                var radio = option.Locator("md-radio");
                await radio.ClickAsync();
            }
            
            await page.WaitForTimeoutAsync(2000);
            j++;

        }

        await page.GetByRole(AriaRole.Button, new() { Name = "Submit" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await page.WaitForTimeoutAsync(1000);
        await page.ReloadAsync();
        await page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await page.WaitForTimeoutAsync(1000);
        LogCourseItemQuiz("Quiz Submitted");
        await CheckScore(page);
    }

    private  async Task<List<QuizResponse>> AskChatGpt(List<QuizQuestion> listQuizQuestions) 
    {
        var template = @"You are a multiple-choice quiz solver and an expert in Google Cloud Arcade (Cloud Skills Boost) content.

Rules:
- Use ONLY the options provided for each question. Never invent options.
- Return ONLY a valid JSON array (no prose, no markdown).
- For multi-select questions (e.g., “Select two”, “Choose all that apply”, “Select all that apply.”), return multiple numbers joined by a comma (no spaces): ""1,3,4"".
- ""question_number"" MUST be an integer.
- ""selected_option"" MUST be a string containing the option number(s).
- If unsure, pick the best answer(s) based on Google Cloud concepts.
- Do NOT include explanations.

Hard constraints:
- For each item, selected_option MUST match: ^\d+(,\d+)*$  (no spaces).
- If the prompt says “Select two/three…” , return exactly that many numbers.
- If the prompt says “Select all that apply.“” , return number of all true answers, must more than 1.
- Never leave selected_option empty; if uncertain, pick the most likely option(s).
- Output ONLY a valid JSON array; no comments or extra text.

Output format (strict):
[
  { ""question_number"": 1, ""selected_option"": ""2"" },
  { ""question_number"": 2, ""selected_option"": ""1,3"" }
]

Questions:
";

        // Loop with index
        for (int i = 0; i < listQuizQuestions.Count; i++)
        {
            var quizQuestion = listQuizQuestions[i];

            template += $@"
Question {i + 1}: {quizQuestion.Question}
";
            for (int j = 0; j < quizQuestion.Answers.Count; j++)
            {
                template += $@"Question {i + 1} answer {j + 1}: {quizQuestion.Answers[j].Answer} 
";
            }

        }

        LogCourseItemQuiz("Asking OpenAI");
        ChatCompletion chatCompletion;
        try
        {
            // Console.WriteLine(template);
            chatCompletion = await client.CompleteChatAsync(template);
        }
        catch (Exception exception)
        {
            LogCourseItemQuiz($"Exception occured: {exception.Message}. need to retake quiz");
            chatCompletion = await client.CompleteChatAsync(template);
        }
        var response = chatCompletion.Content[0].Text;
// Console.WriteLine(response);
        List<QuizResponse> answers = JsonSerializer.Deserialize<List<QuizResponse>>(response, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            IncludeFields = false
        })!;
        return answers;


    }

    private async Task CheckScore(IPage page)
    {
        var currentScore = page.Locator("span.percentage-grade");
        var passingScore = page.Locator("span.passing-percentage");
        if (await currentScore.CountAsync() == 0) LogCourseItemQuiz("Current Score Not Found");
        else
        {
            var scoreText = await currentScore.InnerTextAsync();
            var currentScoreFix = scoreText.Split(":").Last();
            var currentScoreDigits = Regex.Replace(currentScoreFix, @"[^\d]", "");
            var passingScoreText = await passingScore.InnerTextAsync();
            var passingScoreFix = passingScoreText.Split(":").Last();
            var passingScoreDigits = Regex.Replace(passingScoreFix, @"[^\d]", "");
            LogCourseItemQuiz($"Current Score: {currentScoreFix}, Passing Score: {passingScoreFix}");
            if (int.Parse(currentScoreDigits) < int.Parse(passingScoreDigits))
            {
                LogCourseItemQuiz("Score not enough, need to retake quiz");
                throw new Exception("Score not enough, need to retake quiz");
            }
        }
        

        
    }

    public async Task TestAskOpenAI(string question)
    {
        Console.WriteLine(question);
        ChatCompletion completion = await client.CompleteChatAsync(question);
        Console.WriteLine($"[ASSISTANT]: {completion.Content[0].Text}");
    }

}
#pragma warning restore OPENAI001
