using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_Curtain : MonoBehaviour
{
    public Sprite open;
    public SpriteRenderer SprRen;
    public LJH_CurtainFadeOut fadeOut;
    public GameObject curtain;

    public Camera Cam;
    bool isOne;

    void Update()
    {
        if (CheckObj(this.gameObject) && !isOne)
        {           
            fadeOut.anim.SetBool("fadeout", false);
            fadeOut.anim.SetBool("fadein", true);
            isOne = true;
        }
        //else if (!CheckObj(this.gameObject) && isOne)
        //{
        //    isOne = false;
        //    fadeOut.anim.SetBool("fadeout", false);
        //    fadeOut.anim.SetBool("fadein", false);
        //}
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("CutRange"))
        {
            SprRen.sprite = open;           
            fadeOut.anim.SetBool("fadeout",true);
            fadeOut.anim.SetBool("fadein",false);
        }

    }

    public bool CheckObj(GameObject target)
    {
        Vector3 screenPoint = Cam.WorldToViewportPoint(target.transform.position);
        bool onScreen = screenPoint.z > 0 && screenPoint.x > 0 && screenPoint.x < 1 && screenPoint.y > 0 && screenPoint.y < 1;
        return onScreen;
    }
    
}
