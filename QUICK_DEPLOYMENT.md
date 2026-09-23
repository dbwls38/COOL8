# ⚡ 자동 배포 - 빠른 참조 카드

## 🚀 3초 시작 가이드

### GitHub Actions (가장 간단) ⭐
```bash
git push origin main
# ✅ 자동 배포 시작!
```

### Docker (컨테이너)
```bash
docker-compose up -d
# ✅ 서비스 시작!
```

### PowerShell (로컬)
```powershell
.\deploy.ps1 -Target Local
# ✅ 로컬 배포 시작!
```

---

## 📋 설정 체크리스트

### GitHub Actions 설정 (5분)
- [ ] `.github/workflows/deploy.yml` 생성됨 ✅
- [ ] GitHub Secrets 추가
  - [ ] GEMINI_API_KEY
  - [ ] OPENAI_API_KEY
  - [ ] DOCKER_USERNAME (선택)
  - [ ] DOCKER_PASSWORD (선택)
- [ ] `git push` 테스트

### Docker 설정 (10분)
- [ ] Docker Desktop 설치
- [ ] `Dockerfile` 확인 ✅
- [ ] `docker-compose.yml` 확인 ✅
- [ ] `.env` 파일 생성
- [ ] `docker-compose up -d` 실행

### PowerShell 설정 (5분)
- [ ] 실행 정책 설정: `Set-ExecutionPolicy RemoteSigned`
- [ ] `deploy.ps1` 확인 ✅
- [ ] 배포 폴더 설정
- [ ] 스크립트 실행

---

## 🔑 환경 변수

```
GEMINI_API_KEY      # Google Gemini API 키
OPENAI_API_KEY      # OpenAI API 키 (선택)
DOCKER_USERNAME     # Docker Hub 사용자명 (선택)
DOCKER_PASSWORD     # Docker Hub 비밀번호 (선택)
```

### GitHub Secrets 추가
```
Settings > Secrets and variables > Actions > New repository secret
```

### Docker .env 파일
```bash
cat > .env << EOF
GEMINI_API_KEY=your-key
OPENAI_API_KEY=your-key
EOF
```

---

## 📊 배포 명령어

### GitHub Actions
```bash
# 자동 배포 (Git Push)
git push origin main

# 버전 배포 (태그)
git tag v1.0.0
git push origin v1.0.0

# 배포 상황 확인
# → https://github.com/your-repo/actions
```

### Docker
```bash
# 시작
docker-compose up -d

# 중지
docker-compose down

# 상태 확인
docker-compose ps

# 로그 확인
docker-compose logs -f

# 다시 빌드
docker-compose build --no-cache
```

### PowerShell
```powershell
# 로컬 배포
.\deploy.ps1 -Target Local -Environment Dev

# Azure 배포
.\deploy.ps1 -Target Azure -Environment Prod

# Docker 빌드
.\deploy.ps1 -Target Docker -Version 1.0.0

# 도움말
.\deploy.ps1 -?
```

---

## 🔍 배포 확인

### GitHub Actions
```
Repository > Actions > 워크플로우 선택 > 실행 클릭
```

### Docker
```bash
# 컨테이너 상태
docker ps

# 서비스 로그
docker logs -f mcpserver1

# 헬스 확인
curl http://localhost:5000
```

### PowerShell
```bash
# 배포 로그
cat deploy-*.log

# 실행 파일 위치
C:\Apps\McpServer1\McpServer1.exe
```

---

## ⚠️ 문제 해결

### "GitHub Actions 배포 실패"
```
1. Repository > Actions 탭
2. 실패한 워크플로우 클릭
3. 에러 메시지 확인
4. .github/workflows/deploy.yml 수정
5. git push (자동 재시도)
```

### "Docker 포트 충돌"
```bash
# 다른 포트로 변경 (docker-compose.yml)
ports:
  - "5001:5000"

# 또는 기존 컨테이너 정리
docker-compose down
docker system prune -a
```

### "PowerShell 권한 오류"
```powershell
# 실행 정책 변경
Set-ExecutionPolicy RemoteSigned -Scope CurrentUser
.\deploy.ps1
```

---

## 📈 모니터링 대시보드

| 방법 | 모니터링 방법 | 확인 주소 |
|------|---------------|----------|
| **GitHub Actions** | Actions 탭 | github.com/.../actions |
| **Docker** | docker logs | 터미널 |
| **PowerShell** | 배포 로그 | deploy-*.log |

---

## 🎯 배포 흐름

```
코드 작성
   ↓
git add . && git commit -m "message"
   ↓
git push origin main
   ↓
GitHub Actions 자동 실행
├─ 테스트 (✅ PASS)
├─ 빌드 (✅ SUCCESS)
└─ 배포 (✅ DEPLOYED)
   ↓
배포 완료 🎉
```

---

## 💾 파일 구조

```
.github/
  └─ workflows/
	  ├─ deploy.yml           (기본 배포)
	  └─ docker-deploy.yml    (Docker + Azure)

Dockerfile                    (컨테이너 이미지)
docker-compose.yml            (컨테이너 오케스트레이션)
deploy.ps1                    (PowerShell 스크립트)

DEPLOYMENT_GUIDE.md           (상세 가이드)
AUTO_DEPLOYMENT_SUMMARY.md    (요약)
```

---

## 🆘 도움말

### 자세한 가이드
- `DEPLOYMENT_GUIDE.md` - 상세 가이드 (30페이지)
- `AUTO_DEPLOYMENT_SUMMARY.md` - 요약 (10페이지)

### 공식 문서
- GitHub Actions: https://docs.github.com/actions
- Docker: https://docs.docker.com
- Azure: https://learn.microsoft.com/azure
- PowerShell: https://learn.microsoft.com/powershell

---

## ✅ 빠른 체크리스트

### 배포 전
- [ ] 코드 테스트 완료
- [ ] Git 커밋 완료
- [ ] 버전 업데이트
- [ ] 변경사항 문서화

### 배포 중
- [ ] 배포 명령 실행
- [ ] 배포 로그 확인
- [ ] 테스트 통과 확인

### 배포 후
- [ ] 서비스 정상 작동
- [ ] API 키 설정 확인
- [ ] 모니터링 확인
- [ ] 롤백 계획 준비

---

## 🎓 추천 학습 순서

1️⃣ **GitHub Actions 시작** (5분)
   - git push
   - Actions 탭 모니터링

2️⃣ **Docker 이해** (10분)
   - docker-compose up
   - 로그 확인

3️⃣ **통합 배포** (15분)
   - GitHub Actions + Docker
   - Azure 배포

4️⃣ **고급 설정** (30분)
   - 카나리 배포
   - 블루-그린 배포
   - 자동 롤백

---

## 📞 다음 단계

### 지금 선택하세요:

1. **GitHub Actions로 시작**
   ```bash
   git push origin main
   ```

2. **Docker로 테스트**
   ```bash
   docker-compose up -d
   ```

3. **PowerShell로 배포**
   ```powershell
   .\deploy.ps1
   ```

---

**마지막 업데이트**: 2025년 1월
**상태**: ✅ 준비 완료
**난이도**: ⭐ (매우 쉬움)
