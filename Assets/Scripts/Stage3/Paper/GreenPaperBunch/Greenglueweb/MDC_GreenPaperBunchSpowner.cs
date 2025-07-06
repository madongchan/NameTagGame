using UnityEngine;

public class MDC_GreenPaperBunchSpowner : MonoBehaviour
{
    private MDC_GreenGlueweb green_gluedweb;
    public GameObject greenPaperBunch;
    [SerializeField] GameObject parent;
    void Start()
    {
        green_gluedweb = GameObject.Find("green_glueweb").GetComponent<MDC_GreenGlueweb>();
    }
    void Update()
    {
        //거미줄에 종이뭉치가 비어있을 때 종이조각이 생성되게 하는 코드
        if (green_gluedweb.isOnGreenBunch && green_gluedweb.greenpaperCnt == 1)
        {
            GameObject newgreenPaperBunch = GameObject.Instantiate(greenPaperBunch,
                          new Vector3(parent.transform.position.x, parent.transform.position.y, parent.transform.position.z),
                              Quaternion.identity) as GameObject;
            newgreenPaperBunch.transform.parent = parent.transform;
            green_gluedweb.isOnGreenBunch = false;
        }
    }



}
