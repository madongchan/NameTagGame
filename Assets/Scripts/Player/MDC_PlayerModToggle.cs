using UnityEngine;

public class MDC_PlayerModToggle : MonoBehaviour
{
    // 플레이어 모드를 나타내는 게임 오브젝트 배열
    public GameObject[] playerMod;  //물총 0, 부채 1, 색칠 2, 가위 3

    // 플레이어 모드를 열거형으로 정의
    public enum enumMod : int
    {
        WaterGunPlayer,
        FanPlayer,
        ColorPlayer,
        ScissorsPlayer
    }

    // 플레이어의 위치와 크기를 저장할 변수들
    public Vector3 pos, scale;

    // 현재 모드가 원래 상태인지 여부를 나타내는 변수
    public static bool isOriginal;

    // 게임 시작 시 초기화
    private void Start()
    {
        // 초기에는 물총 플레이어 모드를 활성화하고 나머지를 비활성화
        playerMod[(int)enumMod.WaterGunPlayer].SetActive(true);
        playerMod[(int)enumMod.FanPlayer].SetActive(false);
        playerMod[(int)enumMod.ColorPlayer].SetActive(false);
        playerMod[(int)enumMod.ScissorsPlayer].SetActive(false);

        // 초기에는 원래 상태임을 표시
        isOriginal = true;
    }

    // 프레임마다 업데이트
    private void Update()
    {
        // 게임이 종료된 경우 업데이트 중단
        if (GameManager.instance.hp == 0)
            return;

        // 플레이어 모드 위치 감시 함수 호출
        playerMod_Position_monitor();

        // 현재 플레이어 모드를 제외하고 모두 비활성화
        // 키보드 입력이나 게임 매니저의 모드 상태에 따라 플레이어 모드를 활성화 및 비활성화
        // 다운 상태에 따라 변신이 불가능하도록 게임 매니저의 bouncingTime 상태 확인
        if (GameManager.instance.isBounciongTime == false)
        {
            if (GameManager.instance.isWaterMod || Input.GetKeyDown(KeyCode.Alpha1))
            {
                // 물총 플레이어 모드를 활성화하고 나머지를 비활성화
                playerMod[(int)enumMod.WaterGunPlayer].SetActive(true);
                playerMod[(int)enumMod.FanPlayer].SetActive(false);
                playerMod[(int)enumMod.ColorPlayer].SetActive(false);
                playerMod[(int)enumMod.ScissorsPlayer].SetActive(false);

                // 현재는 원래 상태임을 표시
                isOriginal = true;
                MDC_ColorChage.firstolorPlayertoChanger = true;

                // 물총 모드 비활성화
                GameManager.instance.isWaterMod = false;
            }
            if (GameManager.instance.isFanMod || Input.GetKeyDown(KeyCode.Alpha2))
            {
                // 부채 플레이어 모드를 활성화하고 나머지를 비활성화
                playerMod[(int)enumMod.WaterGunPlayer].SetActive(false);
                playerMod[(int)enumMod.FanPlayer].SetActive(true);
                playerMod[(int)enumMod.ColorPlayer].SetActive(false);
                playerMod[(int)enumMod.ScissorsPlayer].SetActive(false);

                // 현재는 원래 상태임을 표시
                isOriginal = true;
                MDC_ColorChage.firstolorPlayertoChanger = true;

                // 부채 모드 비활성화
                GameManager.instance.isFanMod = false;
            }
            if (GameManager.instance.isColorMod == true || Input.GetKeyDown(KeyCode.Alpha3))
            {
                // 색칠 플레이어 모드를 활성화하고 나머지를 비활성화
                playerMod[(int)enumMod.WaterGunPlayer].SetActive(false);
                playerMod[(int)enumMod.FanPlayer].SetActive(false);
                playerMod[(int)enumMod.ColorPlayer].SetActive(true);
                playerMod[(int)enumMod.ScissorsPlayer].SetActive(false);

                // 현재는 변신된 상태임을 표시
                isOriginal = false;

                // 색칠 모드 비활성화
                GameManager.instance.isColorMod = false;
            }
            if (GameManager.instance.isScissorsMod == true || Input.GetKeyDown(KeyCode.Alpha4))
            {
                // 가위 플레이어 모드를 활성화하고 나머지를 비활성화
                playerMod[(int)enumMod.WaterGunPlayer].SetActive(false);
                playerMod[(int)enumMod.FanPlayer].SetActive(false);
                playerMod[(int)enumMod.ColorPlayer].SetActive(false);
                playerMod[(int)enumMod.ScissorsPlayer].SetActive(true);

                // 현재는 원래 상태임을 표시
                isOriginal = true;
                MDC_ColorChage.firstolorPlayertoChanger = true;

                // 가위 모드 비활성화
                GameManager.instance.isScissorsMod = false;
            }
        }
    }

    // 플레이어 모드의 위치와 크기를 감시하여 현재 플레이어 모드를 파악하는 함수
    private void playerMod_Position_monitor()
    {
        for (int i = 0; i < playerMod.Length; i++)
        {
            // 플레이어 배열 중 active가 되있으면 결국, 스킬 활성화된 상태의 값을 얻어오기 위한 것
            if (playerMod[i].activeInHierarchy)
            {
                // 플레이어의 위치와 크기를 얻어와서 변수에 저장
                pos = playerMod[i].transform.position;
                scale = playerMod[i].transform.localScale;
            }

            // 각 플레이어 모드의 위치와 크기를 현재 플레이어 모드에 적용
            playerMod[i].transform.position = pos;
            playerMod[i].transform.localScale = scale;
        }
    }
}
