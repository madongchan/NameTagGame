using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_GreenPaperdropping : MonoBehaviour
{
    public GameObject paperpiece;
    public GameObject dispenser_locked;
    [SerializeField] GameObject parent;
    [Header("회전속도 조절")]
    [SerializeField][Range(1f, 100f)] float rotateSpeed = 50f;
    [Header("종이 생성 쿨타임 조절")]
    [SerializeField][Range(0, 1f)] float createPaperCoolTime = 0.2f;
    private bool isCreatePaper = true;
    private bool isRightRotation = false;
    public bool greenpaperbunchisGrond = false;
    public AudioSource Audio;
    public AudioClip dCreak; //디스펜서 안 돌아가는 소리

    void Update()
    {
        //*레버 회전
        //오른쪽 회전
        if (isRightRotation && !greenpaperbunchisGrond)
        {
            StartCoroutine("RightRotation");
        }
        else if (isRightRotation && greenpaperbunchisGrond)
        {
            StartCoroutine("HarfRightRotation");
            if (!Audio.isPlaying)
            {
                Audio.clip = dCreak;
                Audio.Play();
            }
        }

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("FireBall") && isCreatePaper)
        {
            //Debug.Log("빨간색 종이 떨굼");
            //클론의 컴포넌트에 접근하기 위한 as GameObject;
            if (!greenpaperbunchisGrond)
            {
                GameObject newPaper = GameObject.Instantiate(paperpiece,
                      new Vector3(parent.transform.position.x, parent.transform.position.y - 2.7f, parent.transform.position.z),
                          Quaternion.identity) as GameObject;
                newPaper.GetComponent<SpriteRenderer>().color = Color.green;
                newPaper.transform.SetParent(parent.transform);
            }
            //대충 물총을 맞으면 오른쪽 회전 불 값을 트루로 만든다
            isRightRotation = true;
            isCreatePaper = false;
            StartCoroutine("CreatePaperCoolTime");
        }
    }
    IEnumerator RightRotation()
    {
        for (int i = 0; i < (int)(rotateSpeed / 10); i++)
        {
            transform.Rotate(new Vector3(0, 0, -Time.deltaTime * rotateSpeed), Space.Self);
            yield return null;
        }
        yield return new WaitForSeconds(Time.deltaTime * rotateSpeed);
        isRightRotation = false;
    }
    IEnumerator HarfRightRotation()
    {
        dispenser_locked.SetActive(true);
        for (int i = 0; i < (int)(rotateSpeed / 25); i++)
        {
            transform.Rotate(new Vector3(0, 0, -Time.deltaTime * rotateSpeed), Space.Self);
            yield return null;
        }
        yield return new WaitForSeconds(Time.deltaTime * rotateSpeed);
        isRightRotation = false;
    }
    IEnumerator CreatePaperCoolTime()
    {
        yield return new WaitForSeconds(createPaperCoolTime);
        isCreatePaper = true;
    }
}
