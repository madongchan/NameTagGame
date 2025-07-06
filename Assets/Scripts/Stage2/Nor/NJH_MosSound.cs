using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NJH_MosSound : MonoBehaviour
{
    public AudioClip mosSound;
    AudioSource audioSource;
    public static bool mostouch = false;
    
    // Start is called before the first frame update
    void Start()
    {
        this.audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            mostouch = true;
            if(mostouch == true)
            {
                audioSource.clip = mosSound;
            }
        }
    }
}
