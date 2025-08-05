using System.ComponentModel.DataAnnotations;

namespace NetCoreAI.Project19_CreateStory.Models
{
    // Formdan gelen verileri taşıyacak modelimiz
    public class StoryInputModel
    {
        [Required(ErrorMessage = "Hikaye türü seçimi zorunludur.")]
        public string Genre { get; set; }

        [Required(ErrorMessage = "Ana karakter belirtme zorunludur.")]
        public string Character { get; set; }

        [Required(ErrorMessage = "Hikaye mekanı belirtme zorunludur.")]
        public string Setting { get; set; }

        [Required(ErrorMessage = "Hikaye uzunluğu seçimi zorunludur.")]
        public string Length { get; set; }
    }

    // appsettings.json dosyasından API anahtarını okumak için yardımcı sınıf
    public class GeminiApiSettings
    {
        public string ApiKey { get; set; }
    }

    // Hata modeliniz (genellikle ASP.NET Core MVC şablonlarında otomatik gelir)
    public class ErrorViewModel
    {
        public string RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}