using System.Collections;
using UnityEngine;

public class MDC_GreenGlueweb : MonoBehaviour
{
    [Header("거미줄이 닿은 갯수를 세는 변수")]
    public int greenpaperCnt = 0;
    [Header("종이뭉치가 거미줄에 있는지 확인하는 변수")]
    public bool isOnGreenBunch = false;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("paper_Stage3"))
        {

            if (greenpaperCnt < 2)
            {
                greenpaperCnt++;
            }
            if (greenpaperCnt == 1)
            {
                isOnGreenBunch = true;
            }
        }
        
    }
}
