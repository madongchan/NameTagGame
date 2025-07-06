using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tapeItemYJ : MonoBehaviour
{
    public GameObject tapeItem;
    public GameObject tapeItem2;

    public int followDelay;
    private GameObject parent;

    public bool isTaped;

    public float horizontalInput;

    public AudioSource Audio;
    public AudioClip itemSound;

    //bool isOnetime = false;
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            tapeItem.SetActive(false);
            tapeItem2.SetActive(true);

            isTaped = true;

            Audio.clip = itemSound;
            Audio.Play();
        }
    }
    void Start()
    {
        tapeItem2.SetActive(false);
        parent = GameObject.FindWithTag("Player");

        tapeItem2.transform.localScale = new Vector3(0.7f, 0.9f, 1f);
    }
    private void Update()
    {
        if (isTaped)
        {
            Follow();
            GameManager.instance.isInvincibilityTime = true;
        }
        else
        {
            tapeItem2.SetActive(false); 
            GameManager.instance.isInvincibilityTime = false;
        }
    
    }

    void Follow()
    {
        //������� ������ ũ��� ��ġ ����
        horizontalInput = Input.GetAxisRaw("Horizontal");

        transform.position = new Vector2(parent.transform.position.x - 1, parent.transform.position.y + 2);

        if (parent.transform.localScale == Vector3.one) //������ �� ��
            transform.position = new Vector2(parent.transform.position.x - (float)0.9, parent.transform.position.y + (float)1.8);
        else //���� �� ��
            transform.position = new Vector2(parent.transform.position.x - (float)0.3, parent.transform.position.y + (float)1.8);
    }

}
