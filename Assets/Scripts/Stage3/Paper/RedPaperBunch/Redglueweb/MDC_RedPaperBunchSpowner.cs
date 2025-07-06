using UnityEngine;

public class MDC_RedPaperBunchSpowner : MonoBehaviour
{
    private MDC_RedGlueweb red_gluedweb;
    public GameObject redPaperBunch;
    [SerializeField] GameObject parent;
    void Start()
    {
        red_gluedweb = GameObject.Find("red_glueweb").GetComponent<MDC_RedGlueweb>();
    }
    void Update()
    {
        //거미줄에 종이뭉치가 비어있을 때 종이조각이 생성되게 하는 코드
        if (red_gluedweb.isOnRedBunch && red_gluedweb.redpaperCnt == 1)
        {
            GameObject newredPaperBunch = GameObject.Instantiate(redPaperBunch,
                          new Vector3(parent.transform.position.x, parent.transform.position.y, parent.transform.position.z),
                              Quaternion.identity) as GameObject;
            newredPaperBunch.transform.parent = parent.transform;
            red_gluedweb.isOnRedBunch = false;
        }
    }
    


}
