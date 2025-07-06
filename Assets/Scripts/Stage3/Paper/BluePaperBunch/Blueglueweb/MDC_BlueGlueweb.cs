using System.Collections;
using UnityEngine;

public class MDC_BlueGlueweb : MonoBehaviour
{
    [Header("거미줄이 닿은 갯수를 세는 변수")]
    public int bluepaperCnt = 0;
    [Header("종이뭉치가 거미줄에 있는지 확인하는 변수")]
    public bool isOnBlueBunch = false;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("paper_Stage3"))
        {

            if (bluepaperCnt < 2)
            {
                bluepaperCnt++;
            }
            if (bluepaperCnt == 1)
            {
                isOnBlueBunch = true;
            }
        }
        
    }
}
