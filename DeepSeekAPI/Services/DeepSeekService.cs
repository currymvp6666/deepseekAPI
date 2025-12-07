using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DeepSeekAPI.Services
{
    public class DeepSeekService
    {
        private readonly string apiKey = "sk-787150a5c2ff44ac8e7d0c77f3d24e02";//输入自己的apikey。
        private readonly HttpClient client;
        private readonly string baseUrl = "https://api.deepseek.com";

        public DeepSeekService()
        {
            client = new HttpClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
        }

        public async Task<string> GetReplyAsync(string userMessage)
        {
            var payload = new
            {
                model = "deepseek-chat",
                messages = new[]
                {
                    new { role = "user", content = userMessage }
                }
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{baseUrl}/v1/chat/completions", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorMsg = await response.Content.ReadAsStringAsync();
                return $"API调用失败: {response.StatusCode}, {errorMsg}";
            }

            var result = await response.Content.ReadAsStringAsync();

            string text;
            using (var doc = JsonDocument.Parse(result))
            {
                text = doc.RootElement
                          .GetProperty("choices")[0]
                          .GetProperty("message")
                          .GetProperty("content")
                          .GetString();
            }

            return text;
        }
    }
}
