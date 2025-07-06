using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_PencilBox : MonoBehaviour
{

    public Camera Cam;
    bool isOnetime = false;

    AudioSource Audio;

    private void Awake()
    {
        Cam = GameObject.Find("Main Camera").GetComponent<Camera>();
        Audio = GetComponent<AudioSource>();
    }
    void Start()
    {
        Destroy(gameObject, 10.0f);
    }
    // Update is called once per frame
    void Update()
    {
        transform.Translate(new Vector2(-5.0f * Time.deltaTime, 0 * Time.deltaTime));

        if (CheckObj(this.gameObject) && !isOnetime)
        {
            Audio.Play();
            Audio.loop = true;
            isOnetime = true;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("border"))
        {
            Destroy(gameObject);
        }

    }
    public bool CheckObj(GameObject target)
    {
        Vector3 screenPoint = Cam.WorldToViewportPoint(target.transform.position);
        bool onScreen = screenPoint.z > 0 && screenPoint.x > 0 && screenPoint.x < 1 && screenPoint.y > 0 && screenPoint.y < 1;
        return onScreen;
    }
}
