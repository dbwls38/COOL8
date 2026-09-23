# Gemini 모델 연결 가이드

## 개요

이 프로젝트는 Google Gemini 모델을 C# MCP Server에 통합하는 방법을 보여줍니다. 개발 환경에서는 Mock 구현을 사용하고, 프로덕션 환경에서는 실제 Gemini API를 호출합니다.

---

## 1. Gemini API 키 설정

### 1.1 API 키 발급

1. [Google AI Studio](https://aistudio.google.com/app/apikey) 방문
2. **"Create API Key"** 클릭
3. 새로운 프로젝트에서 API 키 생성
4. API 키를 안전하게 저장

### 1.2 환경 변수 설정

**Windows (PowerShell)**
```powershell
$env:GEMINI_API_KEY="your-api-key-here"
dotnet run
```

**Windows (명령 프롬프트)**
```cmd
set GEMINI_API_KEY=your-api-key-here
dotnet run
```

**Linux/macOS**
```bash
export GEMINI_API_KEY="your-api-key-here"
dotnet run
```

### 1.3 appsettings.json 설정

`appsettings.json` 파일을 다음과 같이 수정:

```json
{
  "OpenAI": {
	"ApiKey": ""
  },
  "Gemini": {
	"ApiKey": "your-api-key-here"
  },
  "Logging": {
	"LogLevel": {
	  "Default": "Information"
	}
  }
}
```

> **주의**: 실제 API 키를 저장소에 커밋하지 마세요!

---

## 2. Gemini 바이패스 방법

### 2.1 Mock 서비스 사용 (개발/테스트)

**자동 바이패스:**
- 환경 변수 `GEMINI_API_KEY`가 설정되지 않으면 자동으로 `MockGeminiService` 사용
- `appsettings.json`의 `Gemini:ApiKey`가 비어있으면 Mock 사용

**Program.cs 설정:**
```csharp
// 환경에 따라 Mock 또는 실제 Gemini 서비스 사용
if (string.IsNullOrEmpty(geminiApiKey) || builder.Environment.IsDevelopment())
{
	builder.Services.AddScoped<IGeminiService, MockGeminiService>();
}
else
{
	builder.Services.AddScoped<IGeminiService>(_ => new GeminiService(geminiApiKey));
}
```

### 2.2 Mock 서비스 테스트

```powershell
# API 키 없이 실행 (Mock 사용)
$env:GEMINI_API_KEY=""
dotnet run
```

---

## 3. Gemini 대화형 상호작용 구현

### 3.1 단일 프롬프트 처리

```csharp
var gptService = /* IGeminiService 인스턴스 */;
var response = await gptService.GetResponseAsync("C#에서 비동기 프로그래밍을 설명해주세요.");
Console.WriteLine(response);
```

### 3.2 대화형 상호작용

```csharp
var conversationHistory = new List<(string Role, string Content)>();

// 첫 번째 메시지
var response1 = await gptService.GetConversationResponseAsync(
	"안녕하세요. C#에 대해 알려주시겠어요?", 
	conversationHistory);

// 두 번째 메시지 (대화 기록 포함)
var response2 = await gptService.GetConversationResponseAsync(
	"비동기/await에 대해 더 자세히 설명해주세요.", 
	conversationHistory);
```

### 3.3 이미지 분석 (Vision API)

```csharp
// Base64 인코딩된 이미지
var base64Image = Convert.ToBase64String(File.ReadAllBytes("image.jpg"));

var analysis = await gptService.AnalyzeImageAsync(
	base64Image, 
	"image/jpeg", 
	"이 이미지에 무엇이 있는지 설명해주세요.");
```

### 3.4 스트리밍 응답

```csharp
await foreach (var chunk in gptService.GetStreamingResponseAsync("Python에서 머신러닝을 배우는 방법"))
{
	Console.Write(chunk);
}
```

---

## 4. MCP Tools로 Gemini 노출

### 4.1 사용 가능한 Tools

#### GetGeminiResponse
단일 프롬프트에 대한 응답

```python
# 예제
gemini.GetGeminiResponse(prompt="C#의 LINQ 사용 예제를 보여주세요.")
```

#### GenerateCodeWithGemini
코드 작성 및 디버깅

```python
gemini.GenerateCodeWithGemini(
	requirement="ASP.NET Core에서 REST API 엔드포인트를 만드는 방법",
	language="C#"
)
```

#### AnalyzeAndSummarizeText
텍스트 분석 및 요약

```python
gemini.AnalyzeAndSummarizeText(
	text="긴 문서 텍스트",
	analysisType="key_points"  # summary, key_points, detailed
)
```

#### AnalyzeImageWithGemini
이미지 분석

```python
gemini.AnalyzeImageWithGemini(
	base64ImageData="base64_encoded_image_data",
	mimeType="image/jpeg",
	prompt="이미지를 설명해주세요."
)
```

#### TranslateText
텍스트 번역

```python
gemini.TranslateText(
	text="번역할 텍스트",
	targetLanguage="Japanese"
)
```

#### AskQuestion
질문 답변

```python
gemini.AskQuestion(
	question="C#의 제네릭은 무엇인가요?",
	complexity="intermediate",
	context="프로그래밍 초보자입니다."
)
```

#### GenerateCreativeContent
창의적인 콘텐츠 생성

```python
gemini.GenerateCreativeContent(
	contentType="story",  # poem, story, script, essay
	topic="모험과 발견",
	length="medium"  # short, medium, long
)
```

---

## 5. 환경별 설정

### 5.1 개발 환경

```bash
# Mock 서비스 사용
$env:GEMINI_API_KEY=""
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet run
```

**특징:**
- Mock 응답 사용
- 실제 API 호출 없음
- 즉시 테스트 가능

### 5.2 프로덕션 환경

```bash
# 실제 API 사용
$env:GEMINI_API_KEY="your-real-api-key"
$env:ASPNETCORE_ENVIRONMENT="Production"
dotnet run
```

**특징:**
- 실제 Gemini API 호출
- API 비용 발생
- 완전한 기능 사용 가능

---

## 6. API 응답 처리

### 6.1 JSON 파싱

현재 구현은 간단한 문자열 추출을 사용합니다. 더 복잡한 JSON 처리를 위해 `System.Text.Json` 사용:

```csharp
using System.Text.Json;

var json = JsonDocument.Parse(responseContent);
var text = json.RootElement
	.GetProperty("candidates")[0]
	.GetProperty("content")
	.GetProperty("parts")[0]
	.GetProperty("text")
	.GetString();
```

### 6.2 에러 처리

```csharp
try
{
	var response = await gptService.GetResponseAsync(prompt);
	Console.WriteLine(response);
}
catch (InvalidOperationException ex)
{
	Console.WriteLine($"API 오류: {ex.Message}");
}
```

---

## 7. 성능 최적화

### 7.1 대화 기록 관리

```csharp
// 메모리 누수 방지를 위해 오래된 대화 제거
private const int MaxHistoryLength = 20;

if (conversationHistory.Count > MaxHistoryLength)
{
	conversationHistory.RemoveAt(0);
}
```

### 7.2 토큰 수 제한

Gemini API는 입력/출력 토큰 수를 제한합니다:
- 짧은 프롬프트로 시작하기
- 불필요한 컨텍스트 제거
- 정기적으로 대화 기록 초기화

---

## 8. 보안 고려사항

- **API 키 보안**
  - `.gitignore`에 `appsettings.json` 추가
  - 환경 변수로만 API 키 관리
  - 로그에 API 키 출력 금지

- **Rate Limiting**
  - API 호출 빈도 모니터링
  - 요청 큐잉 구현 고려

- **입력 검증**
  - 프롬프트 길이 제한
  - 해로운 콘텐츠 필터링

---

## 9. 문제 해결

### 9.1 "API 오류: 401"

**원인**: 잘못된 또는 누락된 API 키

**해결**:
```bash
$env:GEMINI_API_KEY="correct-api-key"
dotnet clean
dotnet build
dotnet run
```

### 9.2 "응답을 생성할 수 없습니다."

**원인**: API 응답 형식 변경 또는 JSON 파싱 오류

**해결**: 
- API 응답 로깅 추가
- JSON 구조 검증
- `System.Text.Json` 사용하여 파싱 개선

### 9.3 메모리 부족

**원인**: 대화 기록이 계속 증가

**해결**:
```csharp
// 정기적으로 대화 기록 초기화
if (conversationHistory.Count > 50)
{
	conversationHistory.Clear();
}
```

---

## 10. 참고 자료

- [Google Gemini API 문서](https://ai.google.dev/docs)
- [Gemini API 호출 가이드](https://ai.google.dev/gemini-api/docs/api-overview)
- [MCP Server 문서](https://modelcontextprotocol.io/)

---

## 라이선스

이 프로젝트는 MIT 라이선스 하에 제공됩니다.
