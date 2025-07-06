using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_BroomStickSpawner : MonoBehaviour
{
    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        //CancelInvoke();
        StopAllCoroutines();
    }

    public GameObject BroomStickPrefab;
    public float interval;

    IEnumerator Start()
    {
        while (true)
        {
            Instantiate(BroomStickPrefab, new Vector2(transform.position.x, transform.position.y), transform.rotation);
            yield return new WaitForSeconds(interval);
        }
    }
}
