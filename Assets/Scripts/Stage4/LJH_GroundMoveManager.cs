using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_GroundMoveManager : MonoBehaviour
{
    public GameObject Ground;
    public GameObject col;
    public GameObject[] groundArray = new GameObject[12];

    public LJH_Stage4Boss stage4;
    public GameObject dChalk;


    private void Start()
    {
        stage4 = GameObject.Find("bos_Stage4_Silther").GetComponent<LJH_Stage4Boss>();
        int index = Ground.gameObject.name.IndexOf("(Clone)");
        if (index > 0)
        {
            Ground.gameObject.name = Ground.gameObject.name.Substring(0, index);
        }
    }
    void Update()
    {
        if (stage4.phase2 == true)
            dChalk.SetActive(true);
        else
            dChalk.SetActive(false);
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            for (int i = 0; i < 12; i++)
            {
                if (groundArray[i].activeSelf==false)
                    groundArray[i].SetActive(true);
            }
            Instantiate(Ground, new Vector3(Ground.transform.position.x, Ground.transform.position.y + 41.0f, 0), transform.rotation);
            col.SetActive(false);
        }
    }
}
