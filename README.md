# 이름표는 멈추지 않아!

자신을 놓고 간 주인을 찾아 이름표가 학교까지 가는 모바일 2D 플랫포머 게임입니다.

<img src="docs/color.gif" width="800" alt="발판 색에 맞춰 캐릭터의 색을 바꾸며 이동하는 스테이지">

[게임 플레이 영상](https://youtu.be/8IWXUfZWquc)

- **출시 및 수상** Google Play 출시, 2022년 홍익대 공모전 우수상
- **개발 기간** 2021.09 ~ 2022.11
- **개발 환경** Unity 2020.3.42f1, C#
- **팀 구성** 6명(그래픽 3명, 클라이언트 3명)
- **담당** 팀장, 클라이언트 개발

직접 작성한 코드는 파일 이름이 `MDC_`로 시작합니다. 아래는 그중 세 가지입니다.

## 1. 네 가지 변신

<img src="docs/transform.gif" width="800" alt="캐릭터가 변신해 온도계 장애물을 공략하는 모습">

물총, 부채, 색칠, 가위로 변신할 수 있습니다. 변신마다 이동과 공격 방식이 달라 각 형태를 별도의 게임 오브젝트로 만들었습니다.

현재 형태의 오브젝트 하나만 활성화합니다. 활성화된 오브젝트의 위치와 크기를 나머지 오브젝트에 계속 복사합니다. 이동 중에 변신해도 같은 자리에서 움직임을 이어갈 수 있습니다. (코드: [MDC_PlayerModToggle.cs](https://github.com/madongchan/NameTagGame/blob/main/Assets/Scripts/Player/MDC_PlayerModToggle.cs#L113-L130))

## 2. 회전하는 보스 탄막

보스가 여러 방향으로 총알을 발사합니다. 발사할 때마다 시작 각도를 바꿔 탄막 전체가 회전하도록 구현했습니다. (코드: [MDC_FireBullets.cs](https://github.com/madongchan/NameTagGame/blob/main/Assets/Scripts/Stage3/Boss/Bullet%20Hell/MDC_FireBullets.cs#L28-L53))

총알은 오브젝트 풀에 보관합니다. 발사할 때 비활성 상태인 총알을 찾아 다시 사용하고, 사용할 수 있는 총알이 없을 때만 새로 생성합니다. (코드: [MDC_BulletPool.cs](https://github.com/madongchan/NameTagGame/blob/main/Assets/Scripts/Stage3/Boss/Bullet%20Hell/MDC_BulletPool.cs#L17-L46))

## 3. 색 맞추기 보스

보스는 레이캐스트로 바닥 끝을 확인하고 방향을 바꿉니다. 돌아설 때마다 직전과 다른 색을 선택합니다. (코드: [MDC_3StageBossMove.cs](https://github.com/madongchan/NameTagGame/blob/main/Assets/Scripts/Stage3/Boss/Move/MDC_3StageBossMove.cs#L112-L167))

보스와 같은 색의 종이를 맞히면 보스의 체력이 줄어듭니다. 다른 색의 종이를 맞히면 보스가 탄막으로 반격합니다. (코드: [같은 색 판정](https://github.com/madongchan/NameTagGame/blob/main/Assets/Scripts/Stage3/Boss/Move/MDC_3StageBossMove.cs#L186-L224))

## 다시 만든다면

### 총알을 찾는 비용 줄이기

현재는 총알을 발사할 때마다 오브젝트 풀을 처음부터 순회합니다. 다시 구현한다면 비활성 상태의 총알을 스택에 따로 보관하고, 발사할 때 하나씩 꺼내 쓰겠습니다.

### 프레임 속도에 따른 탄막 회전 차이 없애기

현재는 총알마다 회전 각도에 `Time.deltaTime`을 더합니다. 이 때문에 프레임 속도에 따라 탄막의 회전 속도가 달라집니다.

다시 구현한다면 한 번의 발사가 끝날 때마다 시작 각도에 미리 정한 각도를 한 번만 더하겠습니다.

## 실행 방법

Unity Hub에서 프로젝트 폴더를 추가하고 Unity `2020.3.42f1`로 엽니다.

## 폴더와 코드

| 경로 또는 파일 이름 | 내용 |
|---|---|
| `MDC_*.cs` | 직접 작성한 클라이언트 코드 |
| `Assets/Plugins` | 외부 도구 iTween 포함 |
| `Assets/Hierarchy 2` | 외부 도구 Hierarchy 2 |

원래 저장소에서 프로젝트를 옮겨 왔기 때문에 개발 당시의 커밋 기록은 남아 있지 않습니다.
