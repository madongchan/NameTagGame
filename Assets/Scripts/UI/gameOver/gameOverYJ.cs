using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class gameOverYJ : MonoBehaviour
{
    // ������Ʈ�� ���� ��Ȱ��ȭ�Ǿ������� ��ũ��Ʈ�� ���Ұ�
    // private pauseTimeYJ time; // priavte���� �����ҰŸ� Find�� ã�ų� ��ũ��Ʈ �־�ߴ�
    // �Ѹ�,,, �ʹ� �����մϴ�,,,, ��¥��
    public GameObject gameOver;

    public AudioSource bgm;
    public AudioClip bgmClip;
    public AudioClip gameover;

    public bool isOnetime = false;

    // ���ӿ���â �߸� �ð� ���߰� �ϱ� ����
    public pauseTimeYJ pauseT;

    Animator anim;
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if (GameManager.instance.hp == 0)
        {
            gameOver.SetActive(true);

            pauseT.Pause();
            //anim.SetTrigger("isDead");

            if (isOnetime==false)
            {
                Debug.Log("DD");
                bgm.clip = gameover;
                bgm.loop = false;
                bgm.Play();

                Invoke("Delay", 5.0f);

                isOnetime = true;
            }
        }
    }
    public void Delay()
    {
        // ���� �� �׳� BGM ������ �ڵ� ����  // ���ӿ��� �� �� �ð��� �������� ���ھ ��ġ�ϸ� ��������� �ٲ���!
     
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            GameManager.instance.hp = 3;

            pauseT.Resume();
            Debug.Log("DD1");

        
        //bgm.clip = bgmClip;
        //bgm.Play();
        //bgm.loop = true;
    }
}
