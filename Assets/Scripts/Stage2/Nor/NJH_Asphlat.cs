using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NJH_Asphlat : MonoBehaviour
{
    public GameObject BurnAnimation;
    private bool isPlayerTouch_HotPlatform = false;
    [Header("플레이어가 핫플랫폼에 있을수있는 시간")]
    public float time = 2.0f;
    public Thermometer thermometer;

    public AudioSource Audio;
    public AudioClip burn;

    coatingItemYJ Coating;
    tapeItemYJ followTape;

    private void Awake()
    {
        Coating = GameObject.Find("Coat").GetComponent<coatingItemYJ>();
        followTape = GameObject.Find("Tape").GetComponent<tapeItemYJ>();
    }
    private void Update()
    {
        //touching the ground and causing damage over time
        if (isPlayerTouch_HotPlatform)
        {
            time -= Time.deltaTime;
        }
        else
        {
            time = 2.0f;
        }

        if (time < 0)
        {
            if (followTape.isTaped)
            {
                followTape.isTaped = false;
                time = 2.0f;
                return;
            }
            this.gameObject.layer = 10;
        }
        else
        {
            this.gameObject.layer = 8;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if ((other.gameObject.CompareTag("Player") && thermometer.windCount > 0))
        {
            BurnAnimation.SetActive(true);
            if (Coating.isCoated)
            {
                isPlayerTouch_HotPlatform = false;
            }
            else
            {
                isPlayerTouch_HotPlatform = true;
            }

            Audio.Play();
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if ((other.gameObject.CompareTag("Player") || thermometer.windCount <= 0))
        {
            BurnAnimation.SetActive(false);
            isPlayerTouch_HotPlatform = false;

            Audio.Pause();
        }
    }
}
