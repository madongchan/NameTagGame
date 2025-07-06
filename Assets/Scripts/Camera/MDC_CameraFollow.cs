using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_CameraFollow : MonoBehaviour
{
    // 추적할 대상들을 저장하는 배열
    public GameObject[] target;

    // 카메라 이동을 부드럽게 하기 위한 스무딩 속도
    public float smoothSpeed = 3;

    // 카메라의 위치를 조정하기 위한 오프셋
    public Vector2 offset;

    // 카메라 이동 제한을 위한 변수들
    public float limitMinX, limitMaxX, limitMinY, limitMaxY;

    // 카메라의 반 너비와 반 높이를 저장할 변수
    float cameraHalfWidth, cameraHalfHeight;

    private void Start()
    {
        // 카메라의 반 너비와 반 높이를 계산
        cameraHalfWidth = Camera.main.aspect * Camera.main.orthographicSize;
        cameraHalfHeight = Camera.main.orthographicSize;
    }

    private void LateUpdate()
    {
        // 모든 대상에 대해 반복
        foreach (GameObject player in target)
        {
            // 대상이 활성화되어 있으면 실행
            if (player.activeInHierarchy)
            {
                // 대상의 위치에 오프셋을 더한 값을 카메라 이동 제한 범위 내에서 조절하여 얻어옴
                Vector3 desiredPosition = new Vector3(
                    Mathf.Clamp(player.transform.position.x + offset.x, limitMinX + cameraHalfWidth, limitMaxX - cameraHalfWidth),   // X
                    Mathf.Clamp(player.transform.position.y + offset.y, limitMinY + cameraHalfHeight, limitMaxY - cameraHalfHeight), // Y
                    -10);                                                                                                           // Z

                // 현재 카메라 위치에서 목표 위치로 Lerp를 사용하여 부드럽게 이동
                transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * smoothSpeed);
            }
        }
    }
}
