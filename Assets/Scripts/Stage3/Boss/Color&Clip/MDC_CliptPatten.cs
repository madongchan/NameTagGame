using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_CliptPatten : MonoBehaviour
{
    //*컬러벽
    public GameObject[] colorwall;
    public bool isColorWallMove = false;
    public bool isColorWallMoving;
    public bool ColorWallDown = true;

    //*클립
    private GameObject[] clip;
    bool isClipMove = false;
    public bool ClipUp = true;

    private void Start()
    {
        
        clip = GameObject.FindGameObjectsWithTag("clip_Stage3");
        foreach (var item in clip)
        {
            item.SetActive(false);
        }
    }

    private void Update()
    {
        //*컬러벽
        if (isColorWallMove)
        {
            if (ColorWallDown)
            {
                isColorWallMoving = true;
                foreach (var item in colorwall)
                {
                    if (item.transform.localPosition.y < 22f)
                    {
                        StartCoroutine("ColorWallUpMove");
                    }
                    else
                    {
                        item.transform.Translate(Vector3.down * 9f * Time.deltaTime);
                    }
                }
            }
            else
            {
                foreach (var item in colorwall)
                {
                    if (item.transform.localPosition.y > 47f)
                    {
                        isColorWallMoving = false;
                        isColorWallMove = false;
                    }
                    else
                    {
                        item.transform.Translate(Vector3.up * 9f * Time.deltaTime);
                    }
                }
            }
        }
        //*클립
        if (isClipMove)
        {
            if (ClipUp)
            {
                foreach (var item in clip)
                {
                    item.SetActive(true);
                    if (item.transform.localPosition.y > 1f)
                    {
                        StartCoroutine("ClipDownMove");
                    }
                    else
                    {
                        item.transform.Translate(Vector3.up * Time.deltaTime);
                    }
                }
            }
            else
            {
                foreach (var item in clip)
                {
                    if (item.transform.localPosition.y < 0.2f)
                    {
                        item.SetActive(false);
                        isClipMove = false;
                    }
                    else
                    {
                        item.transform.Translate(Vector3.down * Time.deltaTime);
                    }
                }
            }
        }
    }
    IEnumerator ColorWallUpMove()
    {
        yield return new WaitForSeconds(4f);
        isClipMove = true;
        if (!ClipUp)
        {
            yield return new WaitForSeconds(2f);
            ColorWallDown = false;
        }
    }
    IEnumerator ClipDownMove()
    {
        yield return new WaitForSeconds(4f);
        ClipUp = false;
    }
}
