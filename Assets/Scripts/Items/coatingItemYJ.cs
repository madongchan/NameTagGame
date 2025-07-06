using UnityEngine;

public class coatingItemYJ : MonoBehaviour
{
    public GameObject coatItem;
    public GameObject followCoat;

    public int followDelay;
    private GameObject parent;

    public bool isCoated = false;

    bool isOnetime = false;

    public AudioSource BGM;
    public AudioSource Audio;
    public AudioSource Audio2;
    public AudioClip itemSound;
    public AudioClip coatingSound;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            coatItem.SetActive(false);

            isCoated = true;
            //Debug.Log("���ð� �浹��");

            followCoat.SetActive(true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("��ü�� �ε���");
    }


    void Start()
    {
        followCoat.SetActive(false);
        parent = GameObject.FindWithTag("Player");
    }
    private void Update()
    {
        if (isCoated)
        {
            Follow();
            GameManager.instance.isInvincibilityTime = true;
            if (!isOnetime)
            {
                BGM.Stop();
                Audio.clip = itemSound;
                Audio.Play();
                Audio2.clip = coatingSound;
                Audio2.Play();

                Invoke("coatingFalse", 8.0f);
                isOnetime = true;
            }
        }
        else
        {
            GameManager.instance.isInvincibilityTime = false;
        }
    }

    void Follow()
    {
        transform.position = new Vector2(parent.transform.position.x, parent.transform.position.y + 1);
    }

    void coatingFalse()
    {
        BGM.Play();
        BGM.loop = true;
        Audio2.Stop();
        isOnetime = false;

        followCoat.SetActive(false);
        coatItem.SetActive(false);
        isCoated = false;
    }
}
