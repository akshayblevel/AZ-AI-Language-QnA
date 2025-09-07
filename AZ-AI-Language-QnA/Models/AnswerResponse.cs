namespace AZ_AI_Language_QnA.Models
{
    public class AnswerResponse
    {
        public string Answer { get; set; } = string.Empty;  
        public double? Confidence { get; set; } = double.MinValue; 
        public string Source { get; set; } = string.Empty;
    }
}
