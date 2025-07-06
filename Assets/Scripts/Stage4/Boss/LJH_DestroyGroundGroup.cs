using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_DestroyGroundGroup : MonoBehaviour
{
    public GameObject refGround;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    void Update()
    {
        // 카메라 하단에 숨겨질 경우에 자동 삭제
        Vector3 view = Camera.main.WorldToScreenPoint(transform.position);
        if (view.y < -50 && !refGround) // 화면 바깥이고 참조할 땅이 없어지면 다 삭제
        {
            Destroy(gameObject);    //스크린 좌표가 -50 이하일시 삭제          
        }
    }
}
