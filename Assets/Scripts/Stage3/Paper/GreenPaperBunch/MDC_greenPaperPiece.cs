using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_greenPaperPiece : MonoBehaviour
{
    [SerializeField] Sprite[] gluewebSprite;
    private MDC_GreenGlueweb green_gluedweb;
    private MDC_GreenRotationPlatform green_rotation_platform;
    private MDC_GreenPaperdropping green_paperdropping;
    int paperSize = 0;
    int paperShape = 0;
    bool isdropping = false; //떨어질수있는지
    bool isPaperMove = false;
    GameObject green_bottom;

    void Start()
    {
        green_bottom = GameObject.Find("green_bottom");
        green_gluedweb = GameObject.Find("green_glueweb").GetComponent<MDC_GreenGlueweb>();
        green_rotation_platform = GameObject.Find("Green_Rotation_Platform_Sprite").GetComponent<MDC_GreenRotationPlatform>();
        green_paperdropping = GameObject.Find("Green_dispenser_tap").GetComponent<MDC_GreenPaperdropping>();
    }
    void Update()
    {
        switch (paperSize)
        {
            case 1:
                ChagePaperShpaeAndColor();
                break;
            case 2:
                ChagePaperShpaeAndColor();
                break;
            case 3:
                ChagePaperShpaeAndColor();
                break;
            default:
                break;
        }
        if (green_rotation_platform.IsFlipZ() == true)
        {
            isdropping = true;
        }
        if (green_rotation_platform.IsFlipZ() == false)
        {
            isdropping = false;
        }
        if (isdropping && paperSize == 3)
        {
            this.transform.parent = null;
            isPaperMove = true;
            StartCoroutine("initPaperCount");
        }
        if (isPaperMove == true)
        {
            transform.position = Vector3.Slerp(transform.position, green_bottom.transform.position, Time.deltaTime * 2f);
        }
        if (Vector3.Distance(transform.position, green_bottom.transform.position) < 0.1f)
        {
            isPaperMove = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("paper_Stage3"))
        {
            if (paperSize < 3)
            {
                paperSize++;
            }
            if (paperShape < 3)
            {
                paperShape++;
            }
        }
        if (other.CompareTag("Boss"))
        {
            paperSize = 0;
            paperShape = 0;
            isdropping = false; //떨어질수있는지
            isPaperMove = false;
            green_gluedweb.greenpaperCnt = 0;
            green_gluedweb.isOnGreenBunch = false;
            green_paperdropping.greenpaperbunchisGrond = false;
            Destroy(this.gameObject);
        }
    }
    void ChagePaperShpaeAndColor()
    {
        //종이 조각이 모일수록 더 커지게 보이게끔
        if (4 > paperSize && paperSize > 0)
        {
            this.transform.localScale = new Vector3(Mathf.Log10(paperSize) + 1.5f, Mathf.Log10(paperSize) + 1.5f, 1);
        }
        if (4 > paperShape && paperShape > 0)
        {
            this.GetComponent<SpriteRenderer>().sprite = gluewebSprite[paperShape - 1];
        }
    }
    IEnumerator initPaperCount()
    {
        green_paperdropping.greenpaperbunchisGrond = true; // 종이가 사라지기 전까지 래버가 안돌아가게끔
        yield return null;
    }
}
