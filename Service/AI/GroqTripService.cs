using AlonAppGame.Models;
using Newtonsoft.Json;

namespace AlonAppGame.Service.AI
{
    public class GroqTripService : IAITripService
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private readonly IAppLogger _logger;

        public GroqTripService(IAppLogger logger)
        {
            _logger = logger;
        }

        public async Task<string> GetTripDetailsAsync(Trip trip)
        {
            try
            {
                string prompt = BuildPrompt(trip);

                var requestBody = new
                {
                    model = AppConfig.GroqModel,
                    messages = new[]
                    {
                        new { role = "user", content = prompt }
                    }
                };

                var json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions");
                request.Headers.Add("Authorization", $"Bearer {AppConfig.GroqApiKey}");
                request.Content = content;

                var response = await _httpClient.SendAsync(request);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"Groq API error: {response.StatusCode} — {responseBody}");
                    throw new Exception($"AI request failed: {response.StatusCode}");
                }

                // התשובה של Groq (פורמט OpenAI):
                // { "choices": [ { "message": { "content": "..." } } ] }
                dynamic parsed = JsonConvert.DeserializeObject(responseBody)!;
                string text = parsed.choices[0].message.content;
                return text.Trim();
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetTripDetails failed: {ex.Message}");
                throw;
            }
        }

        private string BuildPrompt(Trip trip)
        {
            return
                $"You are a hiking trip expert in Israel. Generate detailed, helpful information about this trail:\n\n" +
                $"Trip Name: {trip.Name}\n" +
                $"Regions: {string.Join(", ", trip.Regions)}\n" +
                $"Seasons: {string.Join(", ", trip.Seasons)}\n" +
                $"Trail Length: {string.Join(", ", trip.TrailLengthRanges)}\n" +
                $"Duration: {string.Join(", ", trip.DurationRanges)}\n" +
                $"Difficulty: {string.Join(", ", trip.DifficultyLevels)}\n" +
                $"Water Source on Trail: {(trip.HasWater ? "Yes" : "No")}\n\n" +
                $"Provide a concise but informative description that includes:\n" +
                $"- Brief description of the trail and what makes it special\n" +
                $"- Main points of interest along the way\n" +
                $"- What to bring (gear, water, food)\n" +
                $"- Best time of day/year to visit\n" +
                $"- Practical tips and safety notes\n\n" +
                $"Keep total response under 250 words. Use plain text (no markdown). Respond in English.";
        }
    }
}
