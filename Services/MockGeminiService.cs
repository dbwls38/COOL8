using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace McpServer1.Services;

/// <summary>
/// Gemini 모델의 Mock 구현 (테스트/개발용 바이패스)
/// </summary>
internal class MockGeminiService : IGeminiService
{
    private readonly Dictionary<string, List<(string Role, string Content)>> _conversationHistory;

    public MockGeminiService()
    {
        _conversationHistory = new();
    }

    /// <summary>
    /// 단일 프롬프트에 대한 모의 응답을 반환합니다.
    /// </summary>
    public Task<string> GetResponseAsync(string prompt)
    {
        var mockResponse = $"""
            [Mock Gemini Response]
            프롬프트: {prompt}

            이것은 실제 Gemini API 호출 없이 생성된 모의 응답입니다.
            개발/테스트 환경에서 사용됩니다.
            """;

        return Task.FromResult(mockResponse);
    }

    /// <summary>
    /// 대화 기록을 포함한 모의 대화형 상호작용을 수행합니다.
    /// </summary>
    public Task<string> GetConversationResponseAsync(
        string userMessage,
        List<(string Role, string Content)> conversationHistory)
    {
        conversationHistory.Add(("user", userMessage));

        string mockResponse = conversationHistory.Count switch
        {
            1 => $"첫 번째 메시지를 받았습니다: '{userMessage}'. (Mock Response)",
            2 => $"'{userMessage}'에 대해 더 알고 싶습니다. 계속 대화해봅시다. (Mock Response)",
            3 => $"흥미로운 질문입니다. '{userMessage}' 관련해서 도움을 드리겠습니다. (Mock Response)",
            _ => $"계속해서 '{userMessage}'에 대해 대화하고 있습니다. (Mock Response - 총 {conversationHistory.Count}개 메시지)"
        };

        conversationHistory.Add(("assistant", mockResponse));
        return Task.FromResult(mockResponse);
    }

    /// <summary>
    /// 모의 이미지 분석 응답을 반환합니다.
    /// </summary>
    public Task<string> AnalyzeImageAsync(string base64ImageData, string mimeType, string prompt)
    {
        var mockResponse = $"""
            [Mock Gemini Vision Analysis]
            MIME 타입: {mimeType}
            사용자 프롬프트: {prompt}

            이미지 분석 결과 (Mock):
            - 이미지가 성공적으로 처리되었습니다.
            - 이것은 실제 비전 분석 없이 생성된 모의 응답입니다.
            - 개발/테스트 환경에서 사용됩니다.
            """;

        return Task.FromResult(mockResponse);
    }

    /// <summary>
    /// 스트리밍 모의 응답을 반환합니다.
    /// </summary>
    public async IAsyncEnumerable<string> GetStreamingResponseAsync(string prompt)
    {
        var parts = new[]
        {
            "[Mock Streaming] ",
            "프롬프트가 처리 중입니다: ",
            prompt,
            "\n\n",
            "이것은 ",
            "실제 스트리밍 없이 ",
            "생성된 모의 응답입니다."
        };

        foreach (var part in parts)
        {
            yield return part;
            // 스트리밍 효과를 위해 약간의 지연
            await Task.Delay(100);
        }
    }
}
