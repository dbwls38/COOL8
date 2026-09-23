using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace McpServer1.Services;

/// <summary>
/// 테스트/개발 환경용 Mock GPT 서비스
/// </summary>
internal class MockGptService : IGptService
{
    private readonly Dictionary<string, List<(string Role, string Content)>> _conversationHistory;

    public MockGptService()
    {
        _conversationHistory = new();
    }

    public Task<string> GetResponseAsync(string prompt)
    {
        // 간단한 모의 응답
        return Task.FromResult($"[Mock Response] '{prompt}'에 대한 모의 응답입니다.");
    }

    public Task<string> GetConversationResponseAsync(
        string userMessage,
        List<(string Role, string Content)> conversationHistory)
    {
        // 대화 기록에 메시지 추가
        conversationHistory.Add(("user", userMessage));

        // 이전 메시지를 기반으로 한 모의 응답
        string mockResponse = conversationHistory.Count switch
        {
            1 => $"첫 번째 메시지를 받았습니다: '{userMessage}'",
            2 => $"'{userMessage}'에 대해 더 알고 싶습니다.",
            3 => $"좋은 질문입니다. '{userMessage}' 관련해서 도움을 드리겠습니다.",
            _ => $"계속해서 '{userMessage}'에 대해 대화하고 있습니다. (Mock - 총 {conversationHistory.Count}개 메시지)"
        };

        conversationHistory.Add(("assistant", mockResponse));
        return Task.FromResult(mockResponse);
    }

    public async Task<string> StartConversationAsync(string initialMessage)
    {
        var conversationId = Guid.NewGuid().ToString();
        _conversationHistory[conversationId] = new();

        var response = await GetConversationResponseAsync(initialMessage, _conversationHistory[conversationId]);
        return response;
    }

    public async Task<string> ContinueConversationAsync(string conversationId, string userMessage)
    {
        if (!_conversationHistory.TryGetValue(conversationId, out var history))
        {
            throw new KeyNotFoundException($"대화 세션을 찾을 수 없습니다: {conversationId}");
        }

        return await GetConversationResponseAsync(userMessage, history);
    }
}
