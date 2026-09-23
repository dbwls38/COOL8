using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using ModelContextProtocol.Server;
using McpServer1.Services;

namespace McpServer1.Tools;

/// <summary>
/// Google Gemini 모델과의 상호작용을 제공하는 MCP Tools
/// </summary>
internal class GeminiTools
{
    private readonly IGeminiService _geminiService;
    private readonly Dictionary<string, string> _conversationSessions;

    public GeminiTools(IGeminiService geminiService)
    {
        _geminiService = geminiService;
        _conversationSessions = new();
    }

    [McpServerTool]
    [Description("Gemini 모델에 단일 프롬프트를 전송하고 응답을 받습니다.")]
    public async Task<string> GetGeminiResponse(
        [Description("사용자 프롬프트")] string prompt)
    {
        try
        {
            var response = await _geminiService.GetResponseAsync(prompt);
            return response;
        }
        catch (Exception ex)
        {
            return $"오류 발생: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("Gemini를 사용하여 코드를 작성하거나 디버깅합니다.")]
    public async Task<string> GenerateCodeWithGemini(
        [Description("요구사항 설명")] string requirement,
        [Description("프로그래밍 언어")] string language = "C#")
    {
        var prompt = $"""
            다음 요구사항에 대해 {language} 코드를 작성해주세요:
            {requirement}

            다음을 포함해주세요:
            - 깨끗하고 읽기 쉬운 코드
            - 주요 로직에 대한 주석
            - 에러 처리
            - 타입 안정성
            """;

        try
        {
            var response = await _geminiService.GetResponseAsync(prompt);
            return response;
        }
        catch (Exception ex)
        {
            return $"코드 생성 오류: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("Gemini를 사용하여 텍스트를 분석하고 요약합니다.")]
    public async Task<string> AnalyzeAndSummarizeText(
        [Description("분석할 텍스트")] string text,
        [Description("요약 유형 (summary/key_points/detailed)")] string analysisType = "summary")
    {
        var prompt = analysisType switch
        {
            "key_points" => $"""
                다음 텍스트의 주요 포인트를 3-5개로 정리해주세요:

                {text}

                각 포인트는 한 문장으로 요약해주세요.
                """,
            "detailed" => $"""
                다음 텍스트를 상세히 분석해주세요:

                {text}

                분석 내용:
                1. 주요 메시지
                2. 핵심 개념
                3. 실용적인 응용
                4. 추가 고려사항
                """,
            _ => $"""
                다음 텍스트를 간결하게 요약해주세요 (2-3 문장):

                {text}
                """
        };

        try
        {
            var response = await _geminiService.GetResponseAsync(prompt);
            return response;
        }
        catch (Exception ex)
        {
            return $"분석 오류: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("Gemini Vision을 사용하여 Base64 인코딩된 이미지를 분석합니다.")]
    public async Task<string> AnalyzeImageWithGemini(
        [Description("Base64 인코딩된 이미지 데이터")] string base64ImageData,
        [Description("MIME 타입 (예: image/jpeg, image/png)")] string mimeType = "image/jpeg",
        [Description("이미지 분석 프롬프트")] string prompt = "이 이미지를 분석해주세요.")
    {
        try
        {
            var response = await _geminiService.AnalyzeImageAsync(base64ImageData, mimeType, prompt);
            return response;
        }
        catch (Exception ex)
        {
            return $"이미지 분석 오류: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("Gemini와 대화형 상호작용을 시작합니다.")]
    public async Task<string> StartGeminiConversation(
        [Description("초기 메시지")] string initialMessage)
    {
        try
        {
            var conversationHistory = new List<(string Role, string Content)>();
            var response = await _geminiService.GetConversationResponseAsync(initialMessage, conversationHistory);

            // 간단한 세션 ID 생성 (실제로는 더 복잡한 세션 관리 필요)
            var sessionId = Guid.NewGuid().ToString();
            _conversationSessions[sessionId] = "active";

            return $"[세션 시작]\n{response}";
        }
        catch (Exception ex)
        {
            return $"대화 시작 오류: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("문서 번역을 수행합니다.")]
    public async Task<string> TranslateText(
        [Description("번역할 텍스트")] string text,
        [Description("대상 언어")] string targetLanguage = "English")
    {
        var prompt = $"""
            다음 텍스트를 {targetLanguage}로 번역해주세요:

            {text}

            번역 시 다음을 고려해주세요:
            - 자연스러운 표현
            - 문맥에 맞는 용어 사용
            - 원래 의미 보존
            """;

        try
        {
            var response = await _geminiService.GetResponseAsync(prompt);
            return response;
        }
        catch (Exception ex)
        {
            return $"번역 오류: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("질문에 대한 상세한 답변을 제공합니다.")]
    public async Task<string> AskQuestion(
        [Description("질문")] string question,
        [Description("질문의 복잡도 (simple/intermediate/advanced)")] string complexity = "intermediate",
        [Description("추가 맥락 (선택사항)")] string context = "")
    {
        var complexityGuide = complexity switch
        {
            "simple" => "초보자 수준으로 이해하기 쉽게",
            "advanced" => "전문가 수준으로 깊이 있게",
            _ => "중간 수준으로"
        };

        var prompt = context.Length > 0
            ? $"""
                다음 맥락에서 질문에 {complexityGuide} 답변해주세요:

                맥락: {context}
                질문: {question}
                """
            : $"""
                다음 질문에 {complexityGuide} 답변해주세요:

                {question}
                """;

        try
        {
            var response = await _geminiService.GetResponseAsync(prompt);
            return response;
        }
        catch (Exception ex)
        {
            return $"답변 생성 오류: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("창의적인 텍스트를 생성합니다 (시, 이야기, 대본 등).")]
    public async Task<string> GenerateCreativeContent(
        [Description("콘텐츠 유형 (poem/story/script/essay)")] string contentType = "story",
        [Description("주제 또는 프롬프트")] string topic = "모험",
        [Description("길이 (short/medium/long)")] string length = "medium")
    {
        var lengthGuide = length switch
        {
            "short" => "100-200단어로",
            "long" => "500-800단어로",
            _ => "300-400단어로"
        };

        var contentGuide = contentType switch
        {
            "poem" => $"감정적이고 리듬감 있는 시를 {lengthGuide} 작성해주세요.",
            "script" => $"대사 중심의 스크립트를 {lengthGuide} 작성해주세요.",
            "essay" => $"논리적이고 설득력 있는 에세이를 {lengthGuide} 작성해주세요.",
            _ => $"흥미로운 이야기를 {lengthGuide} 작성해주세요."
        };

        var prompt = $"{contentGuide}\n주제: {topic}";

        try
        {
            var response = await _geminiService.GetResponseAsync(prompt);
            return response;
        }
        catch (Exception ex)
        {
            return $"콘텐츠 생성 오류: {ex.Message}";
        }
    }
}
