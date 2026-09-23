using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace McpServer1.Services;

/// <summary>
/// OpenAI API HTTP 기반 구현
/// </summary>
internal class OpenAiGptService : IGptService
{
    private readonly string _apiKey;
    private const string Model = "gpt-4o-mini";
    private const string ApiUrl = "https://api.openai.com/v1/chat/completions";

    public OpenAiGptService(string apiKey)
    {
        _apiKey = apiKey;
    }

    public async Task<string> GetResponseAsync(string prompt)
    {
        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");

            var requestBody = new
            {
                model = Model,
                messages = new[] { new { role = "user", content = prompt } },
                max_tokens = 1000,
                temperature = 0.7
            };

            var jsonContent = System.Text.Json.JsonSerializer.Serialize(requestBody);
            var content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

            var response = await client.PostAsync(ApiUrl, content);
            if (!response.IsSuccessStatusCode)
            {
                return $"API 오류: {response.StatusCode}";
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            if (responseContent.Contains("\"content\""))
            {
                var startIndex = responseContent.IndexOf("\"content\":\"") + 11;
                var endIndex = responseContent.IndexOf("\"", startIndex);
                return responseContent.Substring(startIndex, endIndex - startIndex);
            }

            return "응답을 생성할 수 없습니다.";
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"OpenAI API 호출 실패: {ex.Message}", ex);
        }
    }

    public async Task<string> GetConversationResponseAsync(
        string userMessage,
        List<(string Role, string Content)> conversationHistory)
    {
        conversationHistory.Add(ValueTuple.Create("user", userMessage));

        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");

            var messages = new List<object>();
            foreach (var (role, content) in conversationHistory)
            {
                messages.Add(new { role, content });
            }

            var requestBody = new
            {
                model = Model,
                messages,
                max_tokens = 2000,
                temperature = 0.7
            };

            var jsonContent = System.Text.Json.JsonSerializer.Serialize(requestBody);
            var httpContent = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

            var response = await client.PostAsync(ApiUrl, httpContent);
            if (!response.IsSuccessStatusCode)
            {
                return $"API 오류: {response.StatusCode}";
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            string assistantResponse = "응답을 생성할 수 없습니다.";

            if (responseContent.Contains("\"content\""))
            {
                var startIndex = responseContent.IndexOf("\"content\":\"") + 11;
                var endIndex = responseContent.IndexOf("\"", startIndex);
                assistantResponse = responseContent.Substring(startIndex, endIndex - startIndex);
            }

            conversationHistory.Add(ValueTuple.Create("assistant", assistantResponse));
            return assistantResponse;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"OpenAI 대화 처리 실패: {ex.Message}", ex);
        }
    }

    public async Task<string> StartConversationAsync(string initialMessage)
    {
        var conversationHistory = new List<(string Role, string Content)>();
        return await GetConversationResponseAsync(initialMessage, conversationHistory);
    }

    public async Task<string> ContinueConversationAsync(string conversationId, string userMessage)
    {
        // 간단한 구현 - 실제로는 세션 저장소 필요
        var conversationHistory = new List<(string Role, string Content)>();
        return await GetConversationResponseAsync(userMessage, conversationHistory);
    }
}
