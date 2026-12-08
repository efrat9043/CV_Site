using CV_Site.Service;
using Microsoft.AspNetCore.Mvc;

namespace CV_Site.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GitHubController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public GitHubController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPortfolio()
        {
            var portfolio = await _gitHubService.GetPortfolioAsync();
            return Ok(portfolio);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchRepositories([FromQuery] string? repoName, [FromQuery] string? language, [FromQuery] string? userName)
        {
            var repositories = await _gitHubService.SearchRepositoriesAsync(repoName, language, userName);
            return Ok(repositories);
        }
    }
}
