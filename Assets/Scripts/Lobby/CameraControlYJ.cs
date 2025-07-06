using UnityEngine;

public class CameraControlYJ : MonoBehaviour
{
    public GameObject player;
    public float smoothSpeed = 3;
    public Vector2 offset;
    public float limitMinX, limitMaxX, limitMinY, limitMaxY;
    float cameraHalfWidth, cameraHalfHeight;

    private void Start()
    {
        cameraHalfWidth = Camera.main.aspect * Camera.main.orthographicSize;
        cameraHalfHeight = Camera.main.orthographicSize;
    }
    private void LateUpdate()
    {

        Vector3 desiredPosition = new Vector3(
            Mathf.Clamp(player.transform.position.x + offset.x, limitMinX + cameraHalfWidth, limitMaxX - cameraHalfWidth),   // X
            Mathf.Clamp(player.transform.position.y + offset.y, limitMinY + cameraHalfHeight, limitMaxY - cameraHalfHeight), // Y
            -10);                                                                                                  // Z
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * smoothSpeed);

    }




    //public GameObject target; // 카메라가 따라갈 대상
    //public float moveSpeed; // 카메라가 따라갈 속도
    //private Vector3 targetPosition; // 대상의 현재 위치

    //void Update()
    //{
    //    // 대상이 있는지 체크
    //    if (target.gameObject != null)
    //    {
    //        // this는 카메라를 의미 (z값은 카메라값을 그대로 유지)
    //        targetPosition.Set(target.transform.position.x, target.transform.position.y, this.transform.position.z);

    //        // vectorA -> B까지 T의 속도로 이동
    //        this.transform.position = Vector3.Lerp(this.transform.position, targetPosition, moveSpeed * Time.deltaTime);
    //    }
    //}
}
