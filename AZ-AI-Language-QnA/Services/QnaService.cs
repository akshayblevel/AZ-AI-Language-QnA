using AZ_AI_Language_QnA.Interfaces;
using AZ_AI_Language_QnA.Models;
using Azure;
using Azure.AI.Language.QuestionAnswering;

namespace AZ_AI_Language_QnA.Services
{
    public class QnaService : IQnaService
    {
        private readonly QuestionAnsweringClient _client;

        public QnaService(IConfiguration config)
        {
            var endpoint = new Uri(config["AzureLanguage:Endpoint"]!);
            var credential = new AzureKeyCredential(config["AzureLanguage:Key"]!);
            _client = new QuestionAnsweringClient(endpoint, credential);
        }

        public async Task<List<AnswerResponse>> AskAsync(string question)
        {
            var project = new QuestionAnsweringProject("akkiquestionanswerkb", "production");
            var response = await _client.GetAnswersAsync(question, project);

            var result = new List<AnswerResponse>();
            foreach (var item in response.Value.Answers)
            {
                result.Add(new AnswerResponse() { Answer = item.Answer, Confidence = item.Confidence, Source = item.Source });
            }

            return result;
        }
    }
}
