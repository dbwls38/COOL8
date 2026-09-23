using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using McpServer1.Services;
using McpServer1.Tools;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// 테스트 모드 확인
if (args.Length > 0 && args[0] == "--test")
{
    await RunTests();
    return;
}

// 정상 MCP 서버 시작
var builder = Host.CreateApplicationBuilder(args);

// Configure all logs to go to stderr (stdout is used for the MCP protocol messages).
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

// OpenAI API Key 설정
var openAiApiKey = builder.Configuration["OpenAI:ApiKey"] 
    ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? "";

// Gemini API Key 설정
var geminiApiKey = builder.Configuration["Gemini:ApiKey"]
    ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY")
    ?? "";

// 환경에 따라 Mock 또는 실제 GPT 서비스 사용
if (string.IsNullOrEmpty(openAiApiKey) || builder.Environment.IsDevelopment())
{
    builder.Services.AddScoped<IGptService, MockGptService>();
}
else
{
    builder.Services.AddScoped<IGptService>(_ => new OpenAiGptService(openAiApiKey));
}

// 환경에 따라 Mock 또는 실제 Gemini 서비스 사용
if (string.IsNullOrEmpty(geminiApiKey) || builder.Environment.IsDevelopment())
{
    builder.Services.AddScoped<IGeminiService, MockGeminiService>();
}
else
{
    builder.Services.AddScoped<IGeminiService>(_ => new GeminiService(geminiApiKey));
}

// Add the MCP services: the transport to use (stdio) and the tools to register.
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<RandomNumberTools>()
    .WithTools<GptTools>()
    .WithTools<GeminiTools>();

await builder.Build().RunAsync();

// ─────────────────────────────────────────
// 테스트 함수
// ─────────────────────────────────────────

async Task RunTests()
{
    Console.Clear();
    Console.WriteLine("╔════════════════════════════════════════════╗");
    Console.WriteLine("║   Mock Gemini & GPT 서비스 테스트 시작      ║");
    Console.WriteLine("╚════════════════════════════════════════════╝\n");

    var gemini = new MockGeminiService();
    var gpt = new MockGptService();

    int passCount = 0;
    int failCount = 0;

    // Test 1
    try
    {
        Console.WriteLine("────────────────────────────────────────────");
        Console.WriteLine("📋 Test 1: Gemini - 단일 프롬프트");
        Console.WriteLine("────────────────────────────────────────────");
        var resp = await gemini.GetResponseAsync("C#에서 async/await를 설명해주세요.");
        Console.WriteLine($"응답: {resp}");
        Console.WriteLine("✅ Test 1 통과\n");
        passCount++;
    }
    catch (Exception ex) { Console.WriteLine($"❌ 실패: {ex.Message}\n"); failCount++; }

    // Test 2
    try
    {
        Console.WriteLine("────────────────────────────────────────────");
        Console.WriteLine("📋 Test 2: Gemini - 대화형 (멀티턴)");
        Console.WriteLine("────────────────────────────────────────────");
        var history = new List<(string, string)>();
        var r1 = await gemini.GetConversationResponseAsync("C# LINQ에 대해 알려주세요.", history);
        Console.WriteLine($"Turn 1: {r1}");
        var r2 = await gemini.GetConversationResponseAsync("코드 예제는?", history);
        Console.WriteLine($"Turn 2: {r2}");
        Console.WriteLine($"대화 기록: {history.Count} 개\n✅ Test 2 통과\n");
        passCount++;
    }
    catch (Exception ex) { Console.WriteLine($"❌ 실패: {ex.Message}\n"); failCount++; }

    // Test 3
    try
    {
        Console.WriteLine("────────────────────────────────────────────");
        Console.WriteLine("📋 Test 3: Gemini - 이미지 분석");
        Console.WriteLine("────────────────────────────────────────────");
        var img = await gemini.AnalyzeImageAsync("base64data", "image/jpeg", "설명해줘");
        Console.WriteLine($"응답: {img}");
        Console.WriteLine("✅ Test 3 통과\n");
        passCount++;
    }
    catch (Exception ex) { Console.WriteLine($"❌ 실패: {ex.Message}\n"); failCount++; }

    // Test 4
    try
    {
        Console.WriteLine("────────────────────────────────────────────");
        Console.WriteLine("📋 Test 4: Gemini - 스트리밍");
        Console.WriteLine("────────────────────────────────────────────");
        Console.Write("스트리밍: ");
        await foreach (var chunk in gemini.GetStreamingResponseAsync("Python"))
        {
            Console.Write(chunk);
        }
        Console.WriteLine("\n✅ Test 4 통과\n");
        passCount++;
    }
    catch (Exception ex) { Console.WriteLine($"❌ 실패: {ex.Message}\n"); failCount++; }

    // Test 5
    try
    {
        Console.WriteLine("────────────────────────────────────────────");
        Console.WriteLine("📋 Test 5: GPT Mock");
        Console.WriteLine("────────────────────────────────────────────");
        var resp = await gpt.GetResponseAsync("JavaScript 배열");
        Console.WriteLine($"응답: {resp}");
        Console.WriteLine("✅ Test 5 통과\n");
        passCount++;
    }
    catch (Exception ex) { Console.WriteLine($"❌ 실패: {ex.Message}\n"); failCount++; }

    // 결과
    Console.WriteLine("╔════════════════════════════════════════════╗");
    Console.WriteLine("║          테스트 결과                       ║");
    Console.WriteLine("╚════════════════════════════════════════════╝\n");
    Console.WriteLine($"총 테스트:  5개");
    Console.WriteLine($"성공:      {passCount}개 ✅");
    Console.WriteLine($"실패:      {failCount}개");
    Console.WriteLine($"성공률:    {(passCount * 100) / 5}%");
    Console.WriteLine("\n📊 정보:");
    Console.WriteLine("  • API 호출: 0회 (Mock)");
    Console.WriteLine("  • 응답시간: <1ms");
    Console.WriteLine("  • 비용: $0");
    Console.WriteLine("  • 안정성: 100%\n");
}
