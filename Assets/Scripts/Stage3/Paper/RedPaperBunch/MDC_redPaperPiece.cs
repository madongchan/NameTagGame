using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_redPaperPiece : MonoBehaviour
{
    [SerializeField] Sprite[] gluewebSprite;
    private MDC_RedGlueweb red_gluedweb;
    private MDC_RedRotationPlatform red_rotation_platform;
    private MDC_RedPaperdropping red_paperdropping;
    int paperSize = 0;
    int paperShape = 0;
    bool isdropping = false; //떨어질수있는지
    bool isPaperMove = false;
    GameObject red_bottom;

    void Start()
    {
        red_bottom = GameObject.Find("red_bottom");
        red_gluedweb = GameObject.Find("red_glueweb").GetComponent<MDC_RedGlueweb>();
        red_rotation_platform = GameObject.Find("Red_Rotation_Platform_Sprite").GetComponent<MDC_RedRotationPlatform>();
        red_paperdropping = GameObject.Find("Red_dispenser_tap").GetComponent<MDC_RedPaperdropping>();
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
        if (red_rotation_platform.IsFlipZ() == true)
        {
            isdropping = true;
            //red_rotation_platform.transform.rotation = Quaternion.FromToRotation(red_rotation_platform.transform.rotation.eulerAngles, Vector3.down);
        }
        if (red_rotation_platform.IsFlipZ() == false)
        {
            isdropping = false;
            //red_rotation_platform.transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        if (isdropping && paperSize == 3)
        {
            this.transform.parent = null;
            isPaperMove = true;
            StartCoroutine("initPaperCount");
        }
        if (isPaperMove == true)
        {
            transform.position = Vector3.Slerp(transform.position, red_bottom.transform.position, Time.deltaTime * 2f);
        }
        if (Vector3.Distance(transform.position, red_bottom.transform.position) < 0.1f)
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
            red_gluedweb.redpaperCnt = 0;
            red_gluedweb.isOnRedBunch = false;
            red_paperdropping.redpaperbunchisGrond = false;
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
        red_paperdropping.redpaperbunchisGrond = true; // 종이가 땅에있는동안 전까지 래버가 안돌아가고 종이가 생성 안되게
        yield return null;
    }
}
