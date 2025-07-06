using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthPoint : MonoBehaviour
{
    //?˜íŠ¸ ê°œìˆ˜ë³„ë¡œ ?¤í”„?¼ì´?¸ê? ê°ê°?´ì–´???€???˜ì •?ˆìŠµ?ˆë‹¤..!
    public GameObject oneHeart;
    public GameObject twoHeart;
    public GameObject threeHeart;

    //public GameObject[] HeartSprites;

    // Start is called before the first frame update
    void Start()
    {
        oneHeart.SetActive(false);
        twoHeart.SetActive(false);
        threeHeart.SetActive(true);
        //foreach (GameObject heart in HeartSprites)
        //{
        //    heart.SetActive(true);
        //}
    }

    // Update is called once per frame
    void Update()
    {
        switch (GameManager.instance.hp)
        {
            case 3:
                oneHeart.SetActive(false);
                twoHeart.SetActive(false);
                threeHeart.SetActive(true);
                //foreach (GameObject heart in HeartSprites)//ë°°ì—´ ?Œë©´??ëª¨ë‘ ?œì„±??
                //    heart.SetActive(true);
                break;
            case 2:
                oneHeart.SetActive(false);
                twoHeart.SetActive(true);
                threeHeart.SetActive(false);
                //HeartSprites[0].SetActive(true);//?˜íŠ¸1ê°?
                //HeartSprites[1].SetActive(true);//?˜íŠ¸2ê°?
                //HeartSprites[2].SetActive(false);//?˜íŠ¸3ê°?
                break;
            case 1:
                oneHeart.SetActive(true);
                twoHeart.SetActive(false);
                threeHeart.SetActive(false);
                //HeartSprites[0].SetActive(true);//?˜íŠ¸1ê°?
                //HeartSprites[1].SetActive(false);//?˜íŠ¸2ê°?
                //HeartSprites[2].SetActive(false);//?˜íŠ¸3ê°?
                break;
            default:
                oneHeart.SetActive(false);
                twoHeart.SetActive(false);
                threeHeart.SetActive(false);
                //foreach (GameObject heart in HeartSprites)//ë°°ì—´ ?Œë©´??ëª¨ë‘ ë¹„í™œ?±í™”
                //    heart.SetActive(false);
                break;
        }
    }
}
