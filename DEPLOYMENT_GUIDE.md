# 🚀 자동 배포 가이드

## 3가지 배포 옵션 비교

| 기능 | GitHub Actions | Docker | PowerShell |
|------|-----------------|--------|-----------|
| **설정 난이도** | ⭐⭐ | ⭐⭐⭐ | ⭐ |
| **자동화** | ✅ 완전 자동 | ✅ 반자동 | ⚠️ 수동 트리거 |
| **비용** | 무료 | 무료 | 무료 |
| **확장성** | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ | ⭐⭐⭐ |
| **권장** | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐ | ⭐⭐⭐ |

---

## 1️⃣ GitHub Actions (권장) ⭐⭐⭐⭐⭐

### 특징
- ✅ GitHub과 통합 (Push/Tag로 자동 배포)
- ✅ .NET 10 지원
- ✅ 무료
- ✅ CI/CD 파이프라인 완성
- ✅ 테스트 자동 실행

### 설정 방법

#### Step 1: 워크플로우 파일 확인
```
✅ .github/workflows/deploy.yml 생성됨
✅ .github/workflows/docker-deploy.yml 생성됨
```

#### Step 2: 환경 변수 설정 (GitHub Secrets)

GitHub 리포지토리 설정에서:

```
Settings > Secrets and variables > Actions
```

추가할 환경 변수:

```
GEMINI_API_KEY      = "your-api-key"
OPENAI_API_KEY      = "your-api-key"
DOCKER_USERNAME     = "your-docker-username"
DOCKER_PASSWORD     = "your-docker-password"
AZURE_CREDENTIALS   = "your-azure-json"
AZURE_RESOURCE_GROUP = "your-rg"
```

#### Step 3: 배포 방법

**방법 A: 자동 배포 (권장)**
```bash
# Git에 Push하면 자동 배포
git add .
git commit -m "Deploy: Add new feature"
git push origin main
```

**방법 B: 버전 태그로 배포**
```bash
# 버전 태그로 공식 릴리스
git tag v1.0.0
git push origin v1.0.0
```

### 자동 배포 흐름

```
1. Push to main
   ↓
2. GitHub Actions 트리거
   ↓
3. dotnet build & test
   ↓
4. dotnet publish
   ↓
5. GitHub Releases 자동 생성
   ↓
6. 배포 완료 ✅
```

---

## 2️⃣ Docker 배포 (클라우드용)

### 특징
- ✅ 컨테이너화
- ✅ 어디든 배포 가능
- ✅ 환경 일관성
- ✅ 스케일링 용이

### 빠른 시작

#### Step 1: Docker 설치
```bash
# Windows: Docker Desktop 설치
https://www.docker.com/products/docker-desktop
```

#### Step 2: 로컬 테스트
```bash
# Docker 이미지 빌드
docker build -t mcpserver1:latest .

# Docker 컨테이너 실행
docker run -d \
  -e GEMINI_API_KEY="your-key" \
  -e OPENAI_API_KEY="your-key" \
  --name mcpserver1 \
  mcpserver1:latest

# 로그 확인
docker logs mcpserver1
```

#### Step 3: Docker Compose (권장)
```bash
# .env 파일 생성
cat > .env << EOF
GEMINI_API_KEY=your-key
OPENAI_API_KEY=your-key
EOF

# 시작
docker-compose up -d

# 상태 확인
docker-compose ps

# 로그
docker-compose logs -f mcpserver1

# 중지
docker-compose down
```

#### Step 4: Docker Hub에 배포
```bash
# 로그인
docker login

# 태그 지정
docker tag mcpserver1:latest your-username/mcpserver1:latest

# 푸시
docker push your-username/mcpserver1:latest
```

#### Step 5: Azure Container Instances에 배포
```bash
# Azure CLI 로그인
az login

# 리소스 그룹 생성
az group create --name mcpserver1-rg --location eastus

# 컨테이너 배포
az container create \
  --resource-group mcpserver1-rg \
  --name mcpserver1-aci \
  --image your-username/mcpserver1:latest \
  --environment-variables \
	GEMINI_API_KEY=your-key \
	OPENAI_API_KEY=your-key \
  --cpu 1 --memory 1.5

# 상태 확인
az container list --resource-group mcpserver1-rg

# 로그
az container logs --resource-group mcpserver1-rg --name mcpserver1-aci
```

---

## 3️⃣ PowerShell 스크립트 배포

### 빠른 시작

#### Step 1: 권한 설정
```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

#### Step 2: 로컬 배포
```powershell
# 스크립트 실행
.\deploy.ps1 -Target Local -Environment Dev

# 결과
✅ 로컬 배포 완료: C:\Apps\McpServer1
```

#### Step 3: Azure 배포
```powershell
# Azure CLI 설치 필요
# https://learn.microsoft.com/cli/azure/install-azure-cli-windows

# 배포
.\deploy.ps1 -Target Azure -Environment Prod

# 결과
✅ Azure 배포 완료
```

#### Step 4: Docker 빌드
```powershell
# Docker 설치 필요

# 배포
.\deploy.ps1 -Target Docker -Environment Prod -Version 1.0.0

# 결과
✅ Docker 배포 완료: mcpserver1:1.0.0
```

---

## 🔄 자동 배포 시나리오

### 시나리오 1: 개발 환경 (Git Push 자동 배포)

```
개발자 코드 작성
  ↓
git push origin develop
  ↓
GitHub Actions 자동 실행
  ├─ dotnet build
  ├─ dotnet test
  ├─ dotnet publish
  └─ 개발 환경에 배포
  ↓
자동 배포 완료 ✅
```

### 시나리오 2: 프로덕션 (버전 태그로 공식 배포)

```
개발 완료
  ↓
git tag v1.0.0
  ↓
git push origin v1.0.0
  ↓
GitHub Actions 자동 실행
  ├─ 모든 테스트 실행
  ├─ Docker 이미지 빌드
  ├─ Docker Hub에 푸시
  ├─ Azure에 배포
  └─ GitHub Releases 생성
  ↓
프로덕션 배포 완료 ✅
```

### 시나리오 3: Docker 컨테이너 배포

```
docker-compose.yml 설정
  ↓
docker-compose up -d
  ↓
자동 실행 및 헬스체크
  ↓
서비스 정상 운영 ✅
```

---

## 🔐 보안 설정

### 1. GitHub Secrets 추가

```yaml
# Repository Settings > Secrets
GEMINI_API_KEY:      "AIzaSy..."
OPENAI_API_KEY:      "sk-..."
DOCKER_USERNAME:     "your-username"
DOCKER_PASSWORD:     "your-password"
AZURE_CREDENTIALS:   "{...json...}"
```

### 2. 환경 변수 보호

```bash
# .env 파일은 Git에 업로드하지 않음
echo ".env" >> .gitignore
echo "*.bak" >> .gitignore
```

### 3. API 키 관리

```csharp
// Program.cs에서 자동으로 환경 변수 읽음
var geminiApiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? "";
var openAiApiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? "";
```

---

## 📊 배포 체크리스트

### 초기 설정

- [ ] GitHub 리포지토리 생성
- [ ] `.github/workflows/` 폴더 확인
- [ ] GitHub Secrets 설정
- [ ] Dockerfile 확인
- [ ] docker-compose.yml 확인

### 배포 전

- [ ] 코드 테스트 완료
- [ ] 버전 업데이트
- [ ] 변경 사항 문서화
- [ ] Git 커밋

### 배포 실행

- [ ] `git push` 또는 `git tag`
- [ ] GitHub Actions 실행 모니터링
- [ ] 배포 로그 확인
- [ ] 서비스 정상 작동 확인

### 배포 후

- [ ] 헬스체크 확인
- [ ] API 키 설정 확인
- [ ] 모니터링 활성화
- [ ] 문제 발생 시 롤백 준비

---

## 🆘 문제 해결

### GitHub Actions 배포 실패

```bash
# 로그 확인
1. Repository > Actions 탭
2. 실패한 워크플로우 클릭
3. 에러 메시지 확인
```

### Docker 빌드 실패

```bash
# 캐시 제거 후 다시 빌드
docker build --no-cache -t mcpserver1:latest .
```

### Azure 배포 실패

```bash
# 로그 확인
az container logs --resource-group mcpserver1-rg --name mcpserver1-aci

# 다시 배포
az container delete --resource-group mcpserver1-rg --name mcpserver1-aci
az container create ...
```

---

## 📈 모니터링

### GitHub Actions

```
https://github.com/your-username/McpServer1/actions
```

### Azure

```bash
# 실시간 로그
az container logs --resource-group mcpserver1-rg --name mcpserver1-aci --follow
```

### Docker

```bash
# 컨테이너 상태
docker ps -a

# 로그
docker logs -f mcpserver1
```

---

## 📝 다음 단계

1. **GitHub Actions 테스트**
   ```bash
   git push origin main
   # → Actions 탭에서 실행 모니터링
   ```

2. **Docker 테스트**
   ```bash
   docker-compose up -d
   # → http://localhost:5000 접속
   ```

3. **실제 배포**
   - 프로덕션 환경 설정
   - 모니터링 추가
   - 백업/복구 계획

---

**자동 배포 설정 완료!** 🎉

다음 중 선택하세요:
- GitHub Actions로 시작
- Docker로 시작
- PowerShell 스크립트로 시작
