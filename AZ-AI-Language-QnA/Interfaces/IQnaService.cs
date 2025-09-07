using AZ_AI_Language_QnA.Models;

namespace AZ_AI_Language_QnA.Interfaces
{
    public interface IQnaService
    {
        Task<List<AnswerResponse>> AskAsync(string question);
    }
}
