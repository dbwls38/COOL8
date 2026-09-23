using System.Collections.Generic;
using System.Threading.Tasks;

namespace McpServer1.Services;

/// <summary>
/// GPT 모델과의 상호작용을 위한 인터페이스
/// </summary>
public interface IGptService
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
    /// 대화 세션을 시작합니다.
    /// </summary>
    Task<string> StartConversationAsync(string initialMessage);

    /// <summary>
    /// 대화 세션을 계속합니다.
    /// </summary>
    Task<string> ContinueConversationAsync(string conversationId, string userMessage);
}
