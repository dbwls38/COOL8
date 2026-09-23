using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace McpServer1.Services;

/// <summary>
/// Google Gemini API HTTP 기반 구현
/// </summary>
internal class GeminiService : IGeminiService
{
    private readonly string _apiKey;
    private const string Model = "gemini-2.0-flash";
    private const string ApiUrl = "https://generativelanguage.googleapis.com/v1beta/models/{0}:generateContent";

    public GeminiService(string apiKey)
    {
        _apiKey = apiKey;
    }

    public async Task<string> GetResponseAsync(string prompt)
    {
        try
        {
            using var client = new HttpClient();
            var url = $"{string.Format(ApiUrl, Model)}?key={_apiKey}";

            var requestBody = new
            {
                contents = new[] { new { parts = new[] { new { text = prompt } } } }
            };

            var jsonContent = System.Text.Json.JsonSerializer.Serialize(requestBody);
            var content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

            var response = await client.PostAsync(url, content);
            if (!response.IsSuccessStatusCode)
            {
                return $"API 오류: {response.StatusCode}";
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            if (responseContent.Contains("\"text\""))
            {
                var startIndex = responseContent.IndexOf("\"text\":\"") + 8;
                var endIndex = responseContent.IndexOf("\"", startIndex);
                return responseContent.Substring(startIndex, endIndex - startIndex);
            }

            return "응답을 생성할 수 없습니다.";
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Gemini API 호출 실패: {ex.Message}", ex);
        }
    }

    public async Task<string> GetConversationResponseAsync(
        string userMessage,
        List<(string Role, string Content)> conversationHistory)
    {
        try
        {
            conversationHistory.Add(ValueTuple.Create("user", userMessage));

            using var client = new HttpClient();
            var url = $"{string.Format(ApiUrl, Model)}?key={_apiKey}";

            var contents = new List<object>();
            foreach (var (role, content) in conversationHistory)
            {
                var geminiRole = role.Equals("assistant", StringComparison.OrdinalIgnoreCase) ? "model" : "user";
                contents.Add(new { role = geminiRole, parts = new[] { new { text = content } } });
            }

            var requestBody = new { contents };

            var jsonContent = System.Text.Json.JsonSerializer.Serialize(requestBody);
            var httpContent = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

            var response = await client.PostAsync(url, httpContent);
            if (!response.IsSuccessStatusCode)
            {
                return $"API 오류: {response.StatusCode}";
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            string assistantResponse = "응답을 생성할 수 없습니다.";

            if (responseContent.Contains("\"text\""))
            {
                var startIndex = responseContent.IndexOf("\"text\":\"") + 8;
                var endIndex = responseContent.IndexOf("\"", startIndex);
                assistantResponse = responseContent.Substring(startIndex, endIndex - startIndex);
            }

            conversationHistory.Add(ValueTuple.Create("assistant", assistantResponse));
            return assistantResponse;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Gemini 대화 처리 실패: {ex.Message}", ex);
        }
    }

    public async Task<string> AnalyzeImageAsync(string base64ImageData, string mimeType, string prompt)
    {
        try
        {
            using var client = new HttpClient();
            var url = $"{string.Format(ApiUrl, Model)}?key={_apiKey}";

            var requestBody = new
            {
                contents = new[] { new 
                { 
                    parts = new object[] 
                    { 
                        new { text = prompt },
                        new { inline_data = new { mime_type = mimeType, data = base64ImageData } }
                    } 
                } }
            };

            var jsonContent = System.Text.Json.JsonSerializer.Serialize(requestBody);
            var content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

            var response = await client.PostAsync(url, content);
            if (!response.IsSuccessStatusCode)
            {
                return $"API 오류: {response.StatusCode}";
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            if (responseContent.Contains("\"text\""))
            {
                var startIndex = responseContent.IndexOf("\"text\":\"") + 8;
                var endIndex = responseContent.IndexOf("\"", startIndex);
                return responseContent.Substring(startIndex, endIndex - startIndex);
            }

            return "이미지 분석을 완료할 수 없습니다.";
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Gemini 비전 분석 실패: {ex.Message}", ex);
        }
    }

    public async IAsyncEnumerable<string> GetStreamingResponseAsync(string prompt)
    {
        var response = await GetResponseAsync(prompt);
        yield return response;
    }
}
