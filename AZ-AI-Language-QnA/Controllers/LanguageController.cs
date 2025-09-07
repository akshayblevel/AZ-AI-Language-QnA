using AZ_AI_Language_QnA.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AZ_AI_Language_QnA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanguageController(IQnaService qnaService) : ControllerBase
    {
        [HttpPost("Ask")]
        public async Task<IActionResult> SentimentAnalysis(string question)
        {
            var result = await qnaService.AskAsync(question);
            return Ok(result);
        }
    }
}
