using UnityEngine;
using UnityEngine.UI;

public class Open2StageYJ : MonoBehaviour
{
    public AudioSource Audio;
    public AudioClip openSound;

    public Animator anim;
    public Button Stage2B;
    public GameObject windP;

    private bool isopen = false;


    private void Start()
    {
        anim.SetBool("isClick", false);
    }
    private void Update()
    {
        if (GameManager.instance.isWaterBossGoal)
        {
            isopen = true;
        }
        else
        {
            isopen = false;
        }        
    }
    public void isClick()
    {
        if (isopen)
        {
            buttonPush();
            Debug.Log("ø≠∏≤");
        }
        else
        {
            Debug.Log("¿·±Ë");
        }
    }
    public void buttonPush()
    {
        anim.SetBool("isClick", true);
        Audio.clip = openSound;
        Audio.Play();
        Invoke("WindOpen", 1.2f);
    }
    public void WindOpen()
    {
        windP.SetActive(true);
        anim.SetBool("isClick", false);
    }
}
