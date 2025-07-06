using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_bluePaperPiece : MonoBehaviour
{
    [SerializeField] Sprite[] gluewebSprite;
    private MDC_BlueGlueweb blue_gluedweb;
    private MDC_BlueRotationPlatform blue_rotation_platform;
    private MDC_BluePaperdropping blue_paperdropping;
    int paperSize = 0;
    int paperShape = 0;
    bool isdropping = false; //떨어질수있는지
    bool isPaperMove = false;
    GameObject blue_bottom;

    void Start()
    {
        blue_bottom = GameObject.Find("blue_bottom");
        blue_gluedweb = GameObject.Find("blue_glueweb").GetComponent<MDC_BlueGlueweb>();
        blue_rotation_platform = GameObject.Find("Blue_Rotation_Platform_Sprite").GetComponent<MDC_BlueRotationPlatform>();
        blue_paperdropping = GameObject.Find("Blue_dispenser_tap").GetComponent<MDC_BluePaperdropping>();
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
        if (blue_rotation_platform.IsFlipZ() == true)
        {
            isdropping = true;
            //blue_rotation_platform.transform.rotation = Quaternion.FromToRotation(blue_rotation_platform.transform.rotation.eulerAngles, Vector3.down);
        }
        if (blue_rotation_platform.IsFlipZ() == false)
        {
            isdropping = false;
            //blue_rotation_platform.transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        if (isdropping && paperSize == 3)
        {
            this.transform.parent = null;
            isPaperMove = true;
            StartCoroutine("initPaperCount");
        }
        if (isPaperMove == true)
        {
            transform.position = Vector3.Slerp(transform.position, blue_bottom.transform.position, Time.deltaTime * 2f);
        }
        if (Vector3.Distance(transform.position, blue_bottom.transform.position) < 0.1f)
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
            blue_gluedweb.bluepaperCnt = 0;
            blue_gluedweb.isOnBlueBunch = false;
            blue_paperdropping.bluepaperbunchisGrond = false;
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
        blue_paperdropping.bluepaperbunchisGrond = true; // 종이가 사라지기 전까지 래버가 안돌아가게끔
        yield return null;
    }
}
