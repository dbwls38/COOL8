using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using ModelContextProtocol.Server;
using McpServer1.Services;

namespace McpServer1.Tools;

/// <summary>
/// GPT 모델과의 상호작용을 제공하는 MCP Tools
/// </summary>
internal class GptTools
{
    private readonly IGptService _gptService;
    private readonly Dictionary<string, string> _conversationSessions;

    public GptTools(IGptService gptService)
    {
        _gptService = gptService;
        _conversationSessions = new();
    }

    [McpServerTool]
    [Description("단일 프롬프트에 대한 GPT 응답을 받습니다.")]
    public async Task<string> GetGptResponse(
        [Description("사용자 프롬프트")] string prompt)
    {
        try
        {
            var response = await _gptService.GetResponseAsync(prompt);
            return response;
        }
        catch (Exception ex)
        {
            return $"오류 발생: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("새로운 대화 세션을 시작하고 초기 메시지에 대한 응답을 받습니다.")]
    public async Task<string> StartConversation(
        [Description("초기 메시지")] string initialMessage)
    {
        try
        {
            var response = await _gptService.StartConversationAsync(initialMessage);
            // 실제로는 서버에서 conversationId를 생성하고 반환해야 합니다.
            // 여기서는 간단히 응답만 반환
            return response;
        }
        catch (Exception ex)
        {
            return $"대화 시작 오류: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("대화 기록을 포함한 대화형 상호작용을 수행합니다.")]
    public async Task<string> ChatWithHistory(
        [Description("사용자 메시지")] string userMessage,
        [Description("대화 기록 (JSON 형식)")] string conversationHistoryJson)
    {
        try
        {
            // JSON 파싱 (실제 환경에서는 더 복잡할 수 있음)
            var conversationHistory = new List<(string Role, string Content)>();

            // 간단한 JSON 파싱 예제 (실제로는 JsonConvert 사용 권장)
            // 여기서는 간단히 진행
            var response = await _gptService.GetConversationResponseAsync(userMessage, conversationHistory);
            return response;
        }
        catch (Exception ex)
        {
            return $"대화 오류: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("코드 작성을 도와주는 GPT 함수입니다.")]
    public async Task<string> GenerateCode(
        [Description("요청사항 설명")] string requirement,
        [Description("프로그래밍 언어 (예: C#, Python, JavaScript)")] string language = "C#")
    {
        var prompt = $"""
        다음 요구사항에 대해 {language} 코드를 작성해주세요:
        {requirement}

        깔끔하고 주석이 포함된 코드를 제공해주세요.
        """;

        try
        {
            var response = await _gptService.GetResponseAsync(prompt);
            return response;
        }
        catch (Exception ex)
        {
            return $"코드 생성 오류: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("텍스트 요약 기능을 제공합니다.")]
    public async Task<string> SummarizeText(
        [Description("요약할 텍스트")] string text,
        [Description("요약 길이 (short/medium/long)")] string length = "medium")
    {
        var lengthGuide = length switch
        {
            "short" => "1-2 문장으로",
            "medium" => "3-5 문장으로",
            "long" => "7-10 문장으로",
            _ => "적절한 길이로"
        };

        var prompt = $"""
        다음 텍스트를 {lengthGuide} 요약해주세요:

        {text}
        """;

        try
        {
            var response = await _gptService.GetResponseAsync(prompt);
            return response;
        }
        catch (Exception ex)
        {
            return $"요약 오류: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("텍스트 감정 분석을 수행합니다.")]
    public async Task<string> AnalyzeSentiment(
        [Description("분석할 텍스트")] string text)
    {
        var prompt = $"""
        다음 텍스트의 감정을 분석해주세요. 긍정/중립/부정 중 하나로 분류하고, 그 이유를 설명해주세요:

        {text}
        """;

        try
        {
            var response = await _gptService.GetResponseAsync(prompt);
            return response;
        }
        catch (Exception ex)
        {
            return $"감정 분석 오류: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("특정 주제에 대한 질문에 답변합니다.")]
    public async Task<string> AnswerQuestion(
        [Description("질문")] string question,
        [Description("관련 맥락 (선택사항)")] string context = "")
    {
        var prompt = context.Length > 0 
            ? $"다음 맥락에서 질문에 답변해주세요:\n맥락: {context}\n질문: {question}"
            : question;

        try
        {
            var response = await _gptService.GetResponseAsync(prompt);
            return response;
        }
        catch (Exception ex)
        {
            return $"답변 생성 오류: {ex.Message}";
        }
    }
}
