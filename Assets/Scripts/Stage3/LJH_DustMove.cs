using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_DustMove : MonoBehaviour
{
    public LJH_Dust dust;
    public GameObject DustSprite;
    public Transform player;
    public Animator anim;
    public JH_FlyBugMove move;

    public bool isOneTime;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        if (move.collisionCoating)
        {
            if (move.isLeft) // �浹 ������ �����̶��
            {
                // �밢�� �������� ������ �̵��ϸ鼭 ȸ���Ѵ�.
                transform.Translate(move.Speed * 10 * Time.deltaTime, move.Speed * 10 * Time.deltaTime, 0);
                DustSprite.transform.Rotate(new Vector3(0, 0, 1000) * Time.deltaTime);
            }
            else if (move.isRight) // �浹 ������ �������̶��
            {
                // �밢�� �������� ������ �̵��ϸ鼭 ȸ���Ѵ�.
                transform.Translate(-move.Speed * 10 * Time.deltaTime, move.Speed * 10 * Time.deltaTime, 0);
                DustSprite.transform.Rotate(new Vector3(0, 0, -1000) * Time.deltaTime);
            }
        }
        else if (dust.chase)
        {
            transform.position = Vector2.MoveTowards(new Vector2(transform.position.x, transform.position.y),
                                                    new Vector2(player.position.x, player.position.y), Time.deltaTime * 3.5f);
            anim.SetTrigger("angry");
        }

        if (move.isStop)
        {
            dust.chase = false;
        }
    }


    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("CutRange") && !isOneTime)
        {
            
            isOneTime = true;
            Instantiate(this.gameObject, this.gameObject.transform.position, this.gameObject.transform.rotation);
        }
    }
}