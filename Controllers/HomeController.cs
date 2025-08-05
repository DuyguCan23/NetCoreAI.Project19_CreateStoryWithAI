using Microsoft.AspNetCore.Mvc;
using NetCoreAI.Project19_CreateStory.Models; // Model namespace'i
using NetCoreAI.Project19_CreateStory.Services; // Servis namespace'i
using System.Diagnostics; // Activity sýnýfý için gerekli

namespace NetCoreAI.Project19_CreateStory.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly GeminiStoryService _geminiStoryService; // Doðrudan servis sýnýfýný kullanýyoruz

        public HomeController(ILogger<HomeController> logger, GeminiStoryService geminiStoryService)
        {
            _logger = logger;
            _geminiStoryService = geminiStoryService; // Servisi Dependency Injection ile alýyoruz
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GenerateStory(StoryInputModel model) // Model tipi StoryInputModel olarak güncellendi
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            try
            {
                // Servis katmanýný çaðýrarak hikaye oluþturuyoruz
                string generatedStory = await _geminiStoryService.GenerateStoryAsync(
                    model.Genre,
                    model.Character,
                    model.Setting,
                    model.Length
                );

                ViewBag.GeneratedStory = generatedStory;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hikaye oluþturulurken bir hata oluþtu.");
                ViewBag.ErrorMessage = ex.Message; // Servisten gelen hata mesajýný gösterelim
            }

            return View("Index", model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}