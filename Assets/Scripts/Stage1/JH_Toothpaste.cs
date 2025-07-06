using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JH_Toothpaste : MonoBehaviour
{
    public GameObject ToothpasteBallPrefab;
    public float interval;

    public AudioSource Audio;
    public AudioClip pop;

    public Camera Cam;

    private void Awake()
    {
        Audio.clip = pop;
        Cam = GameObject.Find("Main Camera").GetComponent<Camera>();
    }

    IEnumerator Start()
    {
        while (true)
        {
            if (CheckObj(this.gameObject))
            {
                Audio.Play();
            }
                

            Instantiate(ToothpasteBallPrefab, new Vector2(transform.position.x,transform.position.y+0.8f), transform.rotation);
            yield return new WaitForSeconds(interval);
        }
    }
    public bool CheckObj(GameObject target)
    {
        Vector3 screenPoint = Cam.WorldToViewportPoint(target.transform.position);
        bool onScreen = screenPoint.z > 0 && screenPoint.x > 0 && screenPoint.x < 1 && screenPoint.y > 0 && screenPoint.y < 1;
        return onScreen;
    }
}
