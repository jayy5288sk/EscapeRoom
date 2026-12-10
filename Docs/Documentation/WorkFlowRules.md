# 워크 플로우 규칙
> Claude Code를 활용해 개발 업무를 수행할 때, 업무의 시작부터 종료까지 따라야 하는 절차.
>
> 각 단계의 세부 양식은 해당 단계에 명시된 문서를 따른다. 이 문서는 **단계의 순서와 진입/종료 조건**만 정의한다.
---

## 전체 흐름

```mermaid
flowchart TD
    Dev[개발] -->|명령| Issue[Github Issue]
    Bug[버그수정] -->|명령| Issue
    Issue -->|착수명령| Briefing[브리핑]
    Docs[문서작성] -->|착수명령| Briefing
    Briefing --> Work["업무 수행 (업무 착수)"]
    Work --> Review[사용자 검수]
    Review -->|반려| Work
    Review -->|승인| Reflect[문서 / 다이어그램 반영]
    Reflect --> Commit[Commit / Push]
    Commit --> PR[PR]
    PR --> Merge[병합]
    Merge --> Close[Issue Close]
```

| 단계 | 수행 주체 | 참고 문서 |
|:---:|:---:|:---:|
| 0. 업무 유형 판별 | Claude | - |
| 1. Github Issue | Claude(문서 작성), 사용자(등록) | `Docs\Documentation\GitHub Issue Rule.md`, `Docs\Template\IssueTemplate.md` |
| 2. 브리핑 | Claude | `Docs\Claude\ClaudeCodeRules.md` |
| 3. 업무 수행 (업무 착수) | Claude(작업) | `Docs\SourceCode\` 하위 문서 |
| 4. 사용자 검수 | 사용자 | - |
| 5. 문서 / 다이어그램 반영 | Claude | `Docs\Documentation\Game Specification Document Rule.md`, `Docs\Template\ImplementDocTemplate.md` |
| 6. Commit / Push | 사용자 | `Docs\Git\CommitConvention.md` |
| 7. PR | Claude(문서 작성), 사용자(등록·검증) | `Docs\Documentation\GitHub Pull Request Rule.md`, `Docs\Template\PullRequestTemplate.md` |
| 8. 병합 | 사용자 | `Docs\Documentation\GitHub Pull Request Rule.md` |
| 9. Issue Close | 사용자 | `Docs\Documentation\GitHub Pull Request Rule.md` |

### 공통 규칙
- 단계는 **한 번에 하나씩** 진행한다. 여러 단계를 한 응답에 묶어서 제시하지 않는다.
  - 예: 브리핑과 작업 결과를 함께 제시하거나, 검수 보고와 문서 반영안을 함께 제시하지 않는다.
- 현재 단계의 종료 조건(사용자의 승인·명령)이 충족된 뒤에만 다음 단계를 제시한다.

### 이 프로젝트의 진행 단위
- 이슈, PR, 기술 문서는 일차(Day) 단위로 하나씩 만든다. 그날 작업의 성격이 크게 다르면 2개까지 나눈다.
  - 이슈 제목은 `Docs\VR_PhysicsEscapeRoom_Plan.md` 14장의 일차 주제를 쓴다.
- 브리핑과 사용자 검수는 작업 항목(기능)마다 진행한다.
- 커밋은 작업 항목마다 나눈다. (`Docs\Git\CommitConvention.md`)
- 하루 작업이 끝나면 `main-develop`을 Push하고 `main`으로 PR을 올려 병합한다.

### 데일리 체크와의 관계
- 데일리 체크는 위 흐름과 별개로 **하루 단위**로 진행하는 일정 점검 절차이다.
- 각 단계에서 데일리 체크를 참조하는 시점과 방법은 `Docs\Documentation\DailyCheck Rule.md`를 따른다.

---

## 0. 업무 유형 판별
- 요청을 받으면 먼저 아래 세 유형 중 하나로 판별한다.

| 유형 | 판별 기준 | 다음 단계 |
|:---:|:---:|:---:|
| 개발 | 새로운 기능 추가, 기존 기능 변경 | `1. Github Issue` |
| 버그수정 | 의도와 다르게 동작하는 기능의 수정 | `1. Github Issue` |
| 문서작성 | 규칙 문서, 기술 문서 작성·수정 | `2. 브리핑` |

- 유형이 모호한 경우 임의로 정하지 않고 사용자에게 질문한다.
- 오타 등 코드가 아닌 단순 수정은 이 워크 플로우를 따르지 않는다. 단, 문서 수정 전 브리핑은 생략하지 않는다.

---

## 1. Github Issue
> 개발, 버그수정 유형에서만 진행한다.

- 이 단계는 `/github-issue` 스킬로 수행한다.
- 이슈로 등록할 필요가 있다고 판단되면, 사용자에게 이슈 작성을 **권유**한다.
- 사용자가 이슈 작성을 명령하면, Claude는 이슈 본문을 작성해 전달한다. 등록은 사용자가 직접 한다.
- 이슈 작성 규칙과 양식은 `Docs\Documentation\GitHub Issue Rule.md`, `Docs\Template\IssueTemplate.md`를 따른다.
- 사용자가 이슈를 등록하고 **착수 명령**을 하기 전까지 다음 단계로 진행하지 않는다.
- 문서작성 유형은 이슈를 생성하지 않는다. 단, 사용자의 명시적인 요청이 있으면 생성한다.

---

## 2. 브리핑
> 착수 명령을 받으면 바로 작업하지 않고, 작업 계획을 먼저 브리핑한 뒤 승인을 받는다.

- 브리핑 양식은 `Docs\Claude\ClaudeCodeRules.md`의 `기능 구현 착수 규칙`을 따른다.
- 이슈가 있는 경우, 이슈의 `작업 내용`과 `완료조건 (DoD)`를 브리핑의 작업 범위와 확인 항목에 반영한다.
- **기존 기능을 수정하거나 연관된 기능을 개발하는 경우**, 기존에 작성된 기술 문서와 다이어그램을 먼저 검토한 후 작업 계획을 수립한다.
  - 검토한 문서는 브리핑에 함께 기재한다.
  - 검토 결과 기존 문서와 요청 내용이 충돌하면, 충돌 지점을 보고하고 사용자의 결정을 받는다.
- 사용자가 브리핑을 **승인**하기 전까지 파일을 생성·수정·삭제하지 않는다.
- 예시는 다음과 같다.

  ```markdown
  **검토한 문서**
  - `Docs\...\PlayerMovement.md` (기존 이동 구조 확인)
  ```

---

## 3. 업무 수행 (업무 착수)
> 승인된 브리핑의 범위 안에서만 작업한다.

### 작업 브랜치
- 모든 작업은 `main-develop`에서 하고, 작업 브랜치는 따로 만들지 않는다.
- 작업 착수 전 현재 브랜치가 `main-develop`인지 확인하고, `main`이면 사용자에게 알린다.

### 작업 진행
- 소스 코드 작업 시 `Docs\SourceCode\` 하위 문서와 `Docs\Claude\TechSpec.md`를 따른다.
- 브리핑의 작업 순서대로 진행하고, 각 단계의 확인 항목을 점검한다.
- 작업 중 브리핑에 없는 파일의 수정이 필요해지면 작업을 멈추고 사용자에게 보고한다.
- 반려 후 재작업하는 경우, 반려 사유에 해당하는 부분만 수정한다. 작업 범위가 바뀌면 `2. 브리핑`으로 돌아간다.

---

## 4. 사용자 검수
> 작업 결과의 승인 여부는 사용자만 결정한다.

- 작업이 끝나면 아래 형식으로 결과를 보고한다.

  ```markdown
  ## 작업 결과: [기능명]

  **변경 파일**
  - 생성: 파일 경로
  - 수정: 파일 경로

  **확인 항목**
  - [x] 확인 완료한 항목
  - [ ] 미검증 항목 (사용자 확인 필요: 예. 유니티 에디터 실행)

  검수 부탁드립니다.
  ```

- Claude가 직접 확인하지 못한 항목은 `미검증`으로 표기한다. 확인하지 않은 것을 완료로 보고하지 않는다.
- **반려**: 반려 사유를 정리해 사용자에게 확인받은 후 `3. 업무 수행`으로 돌아간다.
- **승인**: 사용자의 명시적인 승인 표현이 있을 때만 다음 단계로 진행한다.

---

## 5. 문서 / 다이어그램 반영
> 승인된 결과를 관련 기술 문서와 다이어그램에 반영한다.

- 변경 사항이 기존 기술 문서·다이어그램의 내용과 달라졌다면 해당 문서를 갱신한다.
- 새로운 기능으로 기술 문서가 필요하다면 사용자에게 작성을 권유한다.
- 기술 문서의 작성 규칙과 양식은 `Docs\Documentation\Game Specification Document Rule.md`, `Docs\Template\ImplementDocTemplate.md`를 따른다.
- 기술 문서는 `Docs\ImplementDocs\` 폴더에 누적하여 저장한다.
- 기술 문서는 `6. Commit / Push` 전에 작성하여 구현과 같은 커밋에 포함한다.
- 기능 구현 후에는 기존 기술 문서의 `Features 목록` 표와 다이어그램을 함께 갱신한다.
- 문서의 수정·생성 역시 사용자의 승인 후 진행한다.
- 반영할 문서가 없으면 "반영 대상 없음"으로 보고하고 다음 단계로 넘어간다.

---

## 6. Commit / Push
- Commit, Push는 **사용자가 직접** 수행한다. Claude는 Git 작업을 수행하지 않는다.
- 커밋 메시지와 커밋 단위는 `Docs\Git\CommitConvention.md`를 따른다.
- 커밋은 `main-develop`에 한다. `main`에는 직접 Commit, Push하지 않는다.

---

## 7. PR
- 이 단계는 `/github-pr` 스킬로 수행한다.
- 사용자가 PR 작성을 명령하면 Claude는 PR 본문을 작성해 전달한다. 등록과 검증은 사용자가 직접 한다.
- PR 작성 규칙과 양식은 `Docs\Documentation\GitHub Pull Request Rule.md`, `Docs\Template\PullRequestTemplate.md`를 따른다.
  - base는 `main`, compare는 `main-develop`이다.
  - 이슈의 `완료조건 (DoD)`를 PR 본문의 `완료조건 (DoD)` 섹션에 반영한다.

---

## 8. 병합
- 병합은 사용자가 셀프 리뷰 후 진행한다. Claude는 병합하지 않는다.
- 병합은 `Create a merge commit`으로 한다. `main-develop`은 삭제하지 않고 계속 쓴다.

---

## 9. Issue Close
- PR 본문의 `Closes #번호`로, `main`에 병합될 때 이슈가 자동으로 닫힌다.
- 미달성 `완료조건 (DoD)`가 있으면 PR 본문에서 `Closes #번호` 줄을 빼고, Close 여부는 사용자가 판단한다.
