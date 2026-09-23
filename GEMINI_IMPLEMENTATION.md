# Gemini 모델 연결 바이패스 구현 완료

## 📋 프로젝트 구조

```
McpServer1/
├── Program.cs                    # 메인 진입점 (서비스 등록)
├── Services/
│   ├── IGeminiService.cs         # Gemini 서비스 인터페이스
│   ├── GeminiService.cs          # 실제 Gemini API 구현
│   ├── MockGeminiService.cs      # Mock 구현 (바이패스)
│   ├── IGptService.cs            # GPT 서비스 인터페이스
│   ├── OpenAiGptService.cs       # OpenAI GPT 구현
│   └── MockGptService.cs         # Mock 구현
├── Tools/
│   ├── GeminiTools.cs            # Gemini MCP Tools
│   ├── GptTools.cs               # GPT MCP Tools
│   └── RandomNumberTools.cs      # 예제 Tool
├── appsettings.json              # 설정 파일
├── .mcp/server.json              # MCP 서버 설정
├── GEMINI_GUIDE.md               # Gemini 사용 가이드
└── README.md                     # 프로젝트 설명
```

---

## 🚀 빠른 시작

### 1. 환경 변수 설정 (Optional)

```powershell
# 개발 환경 (Mock 사용)
$env:GEMINI_API_KEY=""
$env:OPENAI_API_KEY=""

# 또는 실제 API 사용
$env:GEMINI_API_KEY="your-gemini-api-key"
$env:OPENAI_API_KEY="your-openai-api-key"
```

### 2. 빌드 및 실행

```bash
cd C:\Users\dbjin\source\repos\McpServer1\

# 빌드
dotnet build

# 실행
dotnet run
```

### 3. Mock 모드 확인

```powershell
# API 키 없이 실행하면 자동으로 Mock 사용
$env:GEMINI_API_KEY=""
dotnet run
```

---

## 🎯 Gemini 바이패스 방법

### 방법 1: 환경 변수 사용 (권장)

```powershell
# Mock 모드 (개발/테스트)
$env:GEMINI_API_KEY=""
dotnet run

# 실제 모드 (프로덕션)
$env:GEMINI_API_KEY="actual-api-key"
dotnet run
```

### 방법 2: appsettings.json 수정

```json
{
  "Gemini": {
	"ApiKey": ""  // 비워두면 Mock 사용
  }
}
```

### 방법 3: 코드에서 강제 설정

```csharp
// Program.cs에서 조건 변경
if (true) // 강제 Mock 사용
{
	builder.Services.AddScoped<IGeminiService, MockGeminiService>();
}
```

---

## 📡 사용 가능한 MCP Tools

### Gemini Tools

| Tool | 설명 | 사용 예 |
|------|------|--------|
| **GetGeminiResponse** | 단일 프롬프트 처리 | `"Python 설치 방법을 설명해주세요."` |
| **GenerateCodeWithGemini** | 코드 생성 | requirement + language |
| **AnalyzeAndSummarizeText** | 텍스트 분석 | text + analysisType |
| **AnalyzeImageWithGemini** | 이미지 분석 | base64Image + prompt |
| **StartGeminiConversation** | 대화 시작 | initialMessage |
| **TranslateText** | 텍스트 번역 | text + targetLanguage |
| **AskQuestion** | 질문 답변 | question + complexity |
| **GenerateCreativeContent** | 창의적 콘텐츠 | contentType + topic |

### GPT Tools

유사하게 GPT 모델용 Tools도 제공됩니다.

---

## 🛠️ 대화형 구현 예제

### 예제 1: 단순 프롬프트

```csharp
// MockGeminiService 사용 (API 키 없음)
var service = new MockGeminiService();
var response = await service.GetResponseAsync("안녕하세요!");
Console.WriteLine(response);
// 출력: [Mock Response] '안녕하세요!'에 대한 모의 응답입니다.
```

### 예제 2: 대화형 상호작용

```csharp
var service = new MockGeminiService();
var history = new List<(string, string)>();

// 첫 번째 메시지
var resp1 = await service.GetConversationResponseAsync("C#란?", history);
Console.WriteLine(resp1);

// 두 번째 메시지 (대화 기록 포함)
var resp2 = await service.GetConversationResponseAsync("더 자세히", history);
Console.WriteLine(resp2);
```

### 예제 3: 실제 API 호출

```csharp
// GEMINI_API_KEY 환경 변수 설정 필수
var service = new GeminiService("your-api-key");

var response = await service.GetResponseAsync(
	"ASP.NET Core의 장점을 설명해주세요.");
Console.WriteLine(response);
```

---

## 🔐 보안 설정

### .gitignore에 추가

```
# API 키 보호
appsettings.json
appsettings.Production.json
.env
.env.local
```

### 환경 변수만 사용

```bash
# 절대 코드에 하드코딩 금지!
# ❌ const string apiKey = "sk-..."; 

# ✅ 환경 변수로만 관리
var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
```

---

## 📊 Mock vs Real 비교

| 항목 | Mock | Real |
|------|------|------|
| **API 호출** | ❌ 없음 | ✅ 있음 |
| **비용** | 무료 | 유료 |
| **응답 시간** | 즉시 | 1-5초 |
| **정확도** | 고정 응답 | 실제 AI |
| **개발** | 빠름 | 느림 |
| **테스트** | 안정적 | 변동 가능 |

---

## 🔍 디버깅 팁

### 1. 어떤 서비스가 사용중인지 확인

```csharp
// Program.cs에 로그 추가
var serviceType = string.IsNullOrEmpty(geminiApiKey) 
	? "MockGeminiService" 
	: "GeminiService";
Console.Error.WriteLine($"Using: {serviceType}");
```

### 2. API 응답 로깅

```csharp
public async Task<string> GetResponseAsync(string prompt)
{
	Console.Error.WriteLine($"[REQUEST] {prompt}");
	var response = await /* API 호출 */;
	Console.Error.WriteLine($"[RESPONSE] {response}");
	return response;
}
```

### 3. Mock 응답 커스터마이징

```csharp
// MockGeminiService.cs 수정
public Task<string> GetResponseAsync(string prompt)
{
	// 테스트 용 고정 응답
	return Task.FromResult("테스트 응답");
}
```

---

## 📈 성능 최적화

### 1. 대화 기록 크기 제한

```csharp
const int MaxHistoryLength = 20;
if (conversationHistory.Count > MaxHistoryLength)
{
	conversationHistory.RemoveRange(0, conversationHistory.Count - MaxHistoryLength);
}
```

### 2. HTTP 클라이언트 재사용

```csharp
// 프로젝트 문제: 매번 new HttpClient() 생성
// 개선: 싱글톤 HttpClient 사용
private static readonly HttpClient _httpClient = new();
```

### 3. 캐싱 추가

```csharp
private readonly Dictionary<string, string> _responseCache = new();

public async Task<string> GetResponseAsync(string prompt)
{
	if (_responseCache.TryGetValue(prompt, out var cached))
		return cached;

	var response = await /* API 호출 */;
	_responseCache[prompt] = response;
	return response;
}
```

---

## ✅ 체크리스트

- [x] Gemini 서비스 인터페이스 생성
- [x] 실제 Gemini API 구현
- [x] Mock Gemini 구현 (바이패스)
- [x] MCP Tools로 노출
- [x] Program.cs 설정
- [x] 환경 변수 지원
- [x] 빌드 성공
- [x] 사용 가이드 문서

---

## 📚 다음 단계

1. **API 키 획득**
   - [Google AI Studio](https://aistudio.google.com/app/apikey)에서 Gemini API 키 발급

2. **테스트**
   ```bash
   $env:GEMINI_API_KEY="your-key"
   dotnet run
   ```

3. **배포**
   - Azure, AWS, Docker 등으로 배포
   - CI/CD 파이프라인 구성

4. **확장**
   - 더 많은 AI 모델 추가 (Claude, Llama 등)
   - 데이터베이스 저장소 추가
   - 사용자 인증 추가

---

## 🆘 문제 해결

### "API 오류: 401"
→ API 키 확인 및 재설정

### "응답을 생성할 수 없습니다."
→ API 응답 형식 확인, JSON 파싱 개선

### 메모리 부족
→ 대화 기록 크기 제한, 정기적 초기화

---

## 📞 지원

더 자세한 정보는 [GEMINI_GUIDE.md](./GEMINI_GUIDE.md)를 참고하세요.

---

**작성일**: 2025년 1월
**버전**: 0.1.0-beta
**라이선스**: MIT
