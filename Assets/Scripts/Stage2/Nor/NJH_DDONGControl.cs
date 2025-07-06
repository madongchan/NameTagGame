using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NJH_DDONGControl : MonoBehaviour
{
    // ���� ������ ���ð��� ���� �Ǵ��ϱ� ���� ������
    public coatingItemYJ Coating;

    // ������ 1ȸ ��ȿ ��� ���� ����
    public tapeItemYJ followTape;

    CapsuleCollider2D capCol;

    private void Awake()
    {
        capCol = GetComponent<CapsuleCollider2D>();
        Destroy(gameObject, 2.5f);
    }
    void Start()
    {
        
        this.gameObject.layer = 10;
    }

    // Update is called once per frame
    void Update()
    {
        Coating = GameObject.Find("Coat").GetComponent<coatingItemYJ>();
        followTape = GameObject.Find("Tape").GetComponent<tapeItemYJ>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("PlatForm") || collision.gameObject.CompareTag("FloorEnemy") || 
            collision.gameObject.CompareTag("Hurricane") 
            || collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("FlyObstacle"))
        {
            Destroy(gameObject);
        }
        else if(transform.position.y < -5.0f)
        {
            Destroy(gameObject);
        }

        // �÷��̾�� �浹�ϸ� ü�� ����
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject, 0.05f);
        }

        // �÷��̾�� �浹�ϰ�, ���û��� �� ���
        if (collision.gameObject.CompareTag("Player") && Coating.isCoated == true)
        {
            capCol.isTrigger = true;
            this.gameObject.layer = 0;

            Destroy(gameObject, 2.0f);
            Destroy(Coating, 0.5f);
        }

        // ������ �������� ���� ������ ���_����
        if (collision.gameObject.CompareTag("Player") && (followTape.isTaped == true))
        {

            capCol.isTrigger = true;
            this.gameObject.layer = 0;

            Destroy(gameObject, 2.0f); // 2�� �ڿ� ������Ʈ�� �ı��Ѵ�.
            Destroy(followTape, 0.5f);
        }
    }
}
