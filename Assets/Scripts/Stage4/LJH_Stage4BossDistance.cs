using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LJH_Stage4BossDistance : MonoBehaviour
{
    public LJH_Stage4Boss boss;
    
    public GameObject distanceUI;
    public Text distanceText;

    private GameObject Player_Object;
    public GameObject Boss_Object; // camTarget으로 하기
    public Animator textBoxAnim;

    bool onetime = false;

    // Update is called once per frame
    void Update()
    {
        if (boss.CheckObjIsInCam(boss.camTarget) == true)
        {
            distanceUI.SetActive(false);
            // Debug.Log(boss.CheckObjIsInCam(boss.camTarget));

            onetime = false;
        }
        else if (boss.CheckObjIsInCam(boss.camTarget) == false)
        {
            if (onetime==false) // update에서 Find는 한번만 호출하게 제한
            {                
                Player_Object = GameObject.FindWithTag("Player");

                distanceUI.SetActive(true);

                // 여기에 뿅 하는 애니메이션
                textBoxAnim.SetTrigger("isTrue");

                onetime = true;
            }
            
            // Debug.Log(boss.CheckObjIsInCam(boss.camTarget));            

            // 여기에 거리 계산하기
            int distance = (int)Player_Object.transform.position.y - (int)Boss_Object.transform.position.y - 6;
            //Debug.Log("distance : "+distance);
            //Debug.Log("player: "+Player_Object.transform.position.y);
            //Debug.Log("boss : "+Boss_Object.transform.position.y);
            distanceText.text = distance.ToString() + "CM 떨어짐";
        }


    }
}
