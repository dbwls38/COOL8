using System.Collections.Generic;
using System.Threading.Tasks;

namespace McpServer1.Services;

/// <summary>
/// Google Gemini 모델과의 상호작용을 위한 인터페이스
/// </summary>
public interface IGeminiService
{
    /// <summary>
    /// 단일 프롬프트에 대한 응답을 받습니다.
    /// </summary>
    Task<string> GetResponseAsync(string prompt);

    /// <summary>
    /// 대화 기록을 포함한 대화형 상호작용을 수행합니다.
    /// </summary>
    Task<string> GetConversationResponseAsync(string userMessage, List<(string Role, string Content)> conversationHistory);

    /// <summary>
    /// 비전 기능을 사용하여 이미지를 분석합니다 (Base64 인코딩된 이미지).
    /// </summary>
    Task<string> AnalyzeImageAsync(string base64ImageData, string mimeType, string prompt);

    /// <summary>
    /// 스트리밍 방식으로 응답을 받습니다.
    /// </summary>
    IAsyncEnumerable<string> GetStreamingResponseAsync(string prompt);
}
