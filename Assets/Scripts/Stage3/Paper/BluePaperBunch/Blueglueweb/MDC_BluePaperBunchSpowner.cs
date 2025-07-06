using UnityEngine;

public class MDC_BluePaperBunchSpowner : MonoBehaviour
{
    private MDC_BlueGlueweb blue_gluedweb;
    public GameObject bluePaperBunch;
    [SerializeField] GameObject parent;
    void Start()
    {
        blue_gluedweb = GameObject.Find("blue_glueweb").GetComponent<MDC_BlueGlueweb>();
    }
    void Update()
    {
        //거미줄에 종이뭉치가 비어있을 때 종이조각이 생성되게 하는 코드
        if (blue_gluedweb.isOnBlueBunch && blue_gluedweb.bluepaperCnt == 1)
        {
            GameObject newbluePaperBunch = GameObject.Instantiate(bluePaperBunch,
                          new Vector3(parent.transform.position.x, parent.transform.position.y, parent.transform.position.z),
                              Quaternion.identity) as GameObject;
            newbluePaperBunch.transform.parent = parent.transform;
            blue_gluedweb.isOnBlueBunch = false;
        }
    }
    


}
