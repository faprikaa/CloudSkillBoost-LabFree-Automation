using System.Text.Json.Serialization;

namespace csb_labfree_automation.Modles;

public class QuizQuestion
{
    public string Question { get; set; }
    public List<QuizAnswer> Answers { get; set; }

    public QuizQuestion(string question, List<QuizAnswer> answers)
    {
        Question = question;
        Answers = answers;
    }
}

public class QuizAnswer
{
    public string Answer { get; set; }

    public QuizAnswer(string answer)
    {
        Answer = answer;   
    }
}

public class QuizResponse
{
    [JsonPropertyName("question_number")]
    public int QuestionNumber { get; set; }
    
    [JsonPropertyName("selected_option")]
    public string SelectedOption { get; set; }
    
    [JsonConstructor] // optional but explicit
    public QuizResponse(int QuestionNumber, string SelectedOption)
    {
        this.QuestionNumber = QuestionNumber;
        this.SelectedOption = SelectedOption;
    }
    
}