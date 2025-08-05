using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json; // JsonSerializer için
using System.Net.Http; // HttpClient için
using Microsoft.Extensions.Logging; // ILogger için
using NetCoreAI.Project19_CreateStory.Models; // GeminiApiSettings modelini kullanmak için

namespace NetCoreAI.Project19_CreateStory.Services
{
    public class GeminiStoryService
    {
        private readonly GeminiApiSettings _geminiApiSettings;
        private static readonly HttpClient _httpClient = new HttpClient(); // HttpClient'ı bir kere oluşturmak daha verimlidir
        private readonly ILogger<GeminiStoryService> _logger; // Logger ekleyelim

        public GeminiStoryService(IOptions<GeminiApiSettings> geminiApiSettings, ILogger<GeminiStoryService> logger)
        {
            _geminiApiSettings = geminiApiSettings.Value;
            _logger = logger;
        }

        public async Task<string> GenerateStoryAsync(string genre, string character, string setting, string length)
        {
            // Prompt oluşturma
            string prompt = $"{genre} türünde bir hikaye yaz. Baş karakterin adı {character}. Hikaye {setting} bölgesinde geçiyor. {length} bir hikaye olsun. Giriş, gelişme ve sonuç içermeli.";

            // Gemini API için istek gövdesi oluşturma
            var requestBody = new
            {
                contents = new[]
                {
                    new {
                        role = "user",
                        parts = new[] { new { text = prompt } }
                    }
                },
                generationConfig = new
                {
                    maxOutputTokens = 1000,
                    temperature = 0.9, // Yaratıcılık derecesi
                    topP = 1,
                    topK = 1
                }
            };

            // JSON'a dönüştürme
            var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            // *** BURADA DEĞİŞİKLİK YAPILDI: gemini-1.5-pro yerine gemini-1.5-flash kullanılıyor ***
            string apiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={_geminiApiSettings.ApiKey}";

            HttpResponseMessage response = null; // Hata durumunda response'a erişmek için

            try
            {
                // API'ye POST isteği gönderme
                response = await _httpClient.PostAsync(apiUrl, jsonContent);

                response.EnsureSuccessStatusCode(); // HTTP hata kodlarını kontrol et

                string responseContent = await response.Content.ReadAsStringAsync();

                // Yanıtı ayrıştırma
                JsonDocument doc = JsonDocument.Parse(responseContent);
                string generatedStory = doc.RootElement
                                            .GetProperty("candidates")[0]
                                            .GetProperty("content")
                                            .GetProperty("parts")[0]
                                            .GetProperty("text")
                                            .GetString();

                return generatedStory;
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Gemini API isteği sırasında bir HTTP hatası oluştu. Durum Kodu: {StatusCode}", response?.StatusCode);
                throw new Exception($"API Bağlantı Hatası: Response status code does not indicate success: {(int?)(response?.StatusCode)}. {httpEx.Message}. Lütfen API anahtarınızın doğru olduğundan ve internet bağlantınızın olduğundan emin olun.", httpEx);
            }
            catch (JsonException jsonEx)
            {
                _logger.LogError(jsonEx, "API yanıtı ayrıştırılırken bir hata oluştu.");
                string rawResponse = response != null ? await response.Content.ReadAsStringAsync() : "Yanıt yok";
                throw new Exception($"Yanıt Ayrıştırma Hatası: {jsonEx.Message}. API'den beklenen formatta bir yanıt gelmemiş olabilir. Ham yanıt: {rawResponse}", jsonEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hikaye oluşturulurken genel bir hata oluştu.");
                throw new Exception("Hikaye oluşturulurken beklenmeyen bir hata oluştu: " + ex.Message, ex);
            }
        }
    }
}