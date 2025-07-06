
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MCD_CheckCamerViewObject : MonoBehaviour
{
    public Camera camera_ = null;
    private float size_x_;
    private float size_y_;
    public GameObject findBoss;
    public Transform Maker;
    public GameObject[] Player;
    [HideInInspector] public Vector3 playerPos;
    private Camera cam;
    [HideInInspector] public bool VisibleBossY;
    [HideInInspector] public float makerPositionY;
    [HideInInspector] public float makerPositionX;
    [HideInInspector] public Quaternion makerRotation;
    public float Bottom
    {
        get
        {
            return size_y_ * -1 + camera_.gameObject.transform.position.y;
        }
    }
    public float Left
    {
        get
        {
            return size_x_ * -1 + camera_.gameObject.transform.position.x;
        }
    }

    public float Right
    {
        get
        {
            return size_x_ + camera_.gameObject.transform.position.x;
        }
    }
    private void Start()
    {
        camera_ = UnityEngine.Camera.main;
        size_x_ = camera_.orthographicSize * Screen.width / Screen.height;
        size_y_ = camera_.orthographicSize;

        cam = UnityEngine.Camera.main;
    }
    private void LateUpdate()
    {
        //Debug.Log($"화면의 왼쪽(Left) x좌표 = " + Left + "오른쪽(Right) x좌표 = " + Right);
        foreach (GameObject players in Player)
        {
            if (players.activeInHierarchy) //플레이어 배열 중 active가 되있으면 결국, 스킬 활성화된 상태의 값을 얻어오기 위한 것
            {
                if (players.activeInHierarchy) //플레이어 배열 중 active가 되있으면 결국, 스킬 활성화된 상태의 값을 얻어오기 위한 것
                {
                    playerPos = players.transform.position;
                }
                players.transform.position = playerPos;
            }
        }
        Vector3 viewPos = cam.WorldToViewportPoint(findBoss.transform.position);

        makerPositionY = Bottom + 9f;

        if (viewPos.x > 0.1f && viewPos.x <= 0.9f)//* 보스가 Y축으로는 안보이지만 x축에서는 존재할 때
        {
            makerPositionX = findBoss.transform.position.x;
            makerRotation = Quaternion.Euler(Vector3.zero);
        }
        else if (findBoss.transform.position.x - playerPos.x < 0)//*플레이어 화면 왼쪽에 보스가 있으면
        {
            if (findBoss.transform.position.x < -50f && Left <= -48.8f) //*보스가 왼쪽 기둥 끝으로 가고 플레이어의 카메라도 더이상 왼쪽 으로 못 갈때
            {
                makerPositionX = Left + 5f;
            }
            else
            {
                makerPositionX = Left + 5f;
            }
            LookAtBoss();
        }
        else//*플레이어 화면 오른쪽에 보스가 있으면
        {
            if (findBoss.transform.position.x > 50f && playerPos.x > 48.8f)
            {
                makerPositionX = Right - 5f;
            }
            else
            {
                makerPositionX = Right - 5f;
            }
            LookAtBoss();
        }
    }
    private void LookAtBoss()
    {
        Vector2 direction = new Vector2(
                Maker.position.x - findBoss.transform.position.x,
                Maker.position.y - findBoss.transform.position.y);
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion angleAxis = Quaternion.AngleAxis(angle - 90f, Vector3.forward);
        makerRotation = angleAxis;
    }
}
