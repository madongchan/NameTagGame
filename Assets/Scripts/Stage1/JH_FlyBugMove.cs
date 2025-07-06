using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
 �����ĸ� �������� ����ϴ� ��ũ��Ʈ_LJH
 */

public class JH_FlyBugMove : MonoBehaviour
{
    // ��Ȱ��ȭ �� Invoke �����Ͽ� ����ȭ
    void OnDisable()
    {
        CancelInvoke();
    }

    // ���� ������ ���ð��� ���� �Ǵ��ϱ� ���� ������
    public coatingItemYJ Coating;

    // �����ĸ� �̵��ӵ��� ����ϴ� ����
    public float Speed; 

    Rigidbody2D rigid;
    // �ൿ��ǥ �����ϴ� ����
    public int nextMove = 1; 
    float nextThinkTime;

    // �����ĸ��� �̹��� �ø��� ���� ��������Ʈ ������
    public SpriteRenderer flyBugRenderer;

    public Animator anim;
    private BoxCollider2D boxCol;

    // �����ĸ��� �װԵǸ� �̵��� ���߰� �ϴ� ����, ���� ������ �߰� ���߰��ϹǷ� public
    public bool isStop = false;

    // �����ĸ� ���� �� ����Ǵ� ����
    public AudioSource Audio;
    public AudioClip death;

    // �÷��̾ ���� ������ �� �����ĸ��� ���� ���⿡ ���� �������� ������ �����ϴ� ������
    public bool collisionCoating;
    public bool isRight;
    public bool isLeft;

    // �ĸ�ó�� ���� �������� ���� ���� ������� �ڽ� ������Ʈ
    public GameObject flybugObj;

    // ��Ʈ ������ ����� ���� ���� �Ҵ��� ������Ʈ
    public GameObject heartItem;

    // ������ 1ȸ ��ȿ ��� ���� ����
    public tapeItemYJ tapeItem;
    public bool isTapeItem;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        boxCol = GetComponent<BoxCollider2D>();
        Audio = GameObject.Find("SFx(enemy)").GetComponent<AudioSource>();
      
        Think();
    }
    void Update()
    {      
        // �ൿ ��ǥ�� ���� �̹��� �ø��ϴ� ���ǹ�
        if (nextMove == 1)
            flyBugRenderer.flipX = true;
        else if(nextMove == -1)
            flyBugRenderer.flipX = false;
        // �����ĸ��� ��� �ְ� ���û��� �÷��̾�� �浹�� �Ͼ�� ���� ��쿡
        if (!isStop && !collisionCoating)
        {
            // �⺻���� ������
            transform.Translate(nextMove * Speed * Time.deltaTime, 0, 0);

            // �������� üũ 
            Vector2 frontVec = new Vector2(rigid.position.x + ((float)nextMove / 3), rigid.position.y);
            Debug.DrawRay(frontVec, Vector3.down, new Color(0, 1, 0)); // DrawRay�� �ǽð����� Ȯ�ο뵵�� ���
            RaycastHit2D rayHit = Physics2D.Raycast(frontVec, Vector3.down, 1, LayerMask.GetMask("Platform"));

            if (rayHit.collider == null) // �׻� �浹�� �־����
            {
                nextMove *= -1; // ���������� ���� ��ȯ
                CancelInvoke(); // ���� �������� Invoke ���缭 �浹 ����
                // nextThinkTime���� �����ϰ������ν� �������δ� ���� �̵����� �����ϴ� ����� ������
                Invoke("Think", nextThinkTime); 
            }
        } // ���û��� �÷��̾�� �浹 ��
        else if (!isStop && collisionCoating)
        {
            if (isLeft) // �浹 ������ �����̶��
            {
                // �밢�� �������� ������ �̵��ϸ鼭 ȸ���Ѵ�.
                transform.Translate(Speed * 10 * Time.deltaTime, Speed * 10 * Time.deltaTime, 0);
                flybugObj.transform.Rotate(new Vector3(0, 0, 1000) * Time.deltaTime);
            }
            else if (isRight) // �浹 ������ �������̶��
            {
                // �밢�� �������� ������ �̵��ϸ鼭 ȸ���Ѵ�.
                transform.Translate(-Speed * 10 * Time.deltaTime, Speed * 10 * Time.deltaTime, 0);
                flybugObj.transform.Rotate(new Vector3(0, 0, -1000) * Time.deltaTime);
            }
        }

        // ������ ���¶�� �ѹ� �浹 ���� �� ������ �����
        if (tapeItem.isTaped == true)
        {
            isTapeItem = true;
            boxCol.isTrigger = true;
            this.gameObject.layer = 0;
        }
    }

    void Think()
    {   
        // 1.5�ʿ��� 3�� ������ �ð��� ������
        float nextThinkTime = Random.Range(1.5f, 3f);

        // ��͸� ����Ͽ� ��� �����̰���
        Invoke("Think", nextThinkTime); 
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // �÷��̾�� �浹�ϰ�, ���û��� �� ���
        //if (collision.gameObject.CompareTag("Player") && Coating.isCoated == true)
        if (collision.gameObject.CompareTag("coatItem") && Coating.isCoated == true)
        {


            // death���� Ŭ������ ��ü �� �����Ѵ�.
            // Audio.clip = death;
            Audio.Play();
                        
            collisionCoating = true; // ���ð� �浹���� �˷��ش�.
            rigid.freezeRotation = false; // �����ĸ��� ȸ�� ������ Ǯ���ش�.

            // �÷��̾ ������ ���
            if (collision.gameObject.transform.position.x - this.transform.position.x < 0) 
                isLeft = true;
            // �÷��̾ �������� ���
            else if (collision.gameObject.transform.position.x - this.transform.position.x >= 0)             
                isRight = true;
        }

        // �Ѿ˰� �浹�� ���
        if (collision.gameObject.CompareTag("FireBall"))
        {

            GameManager.instance.killEnemyCount++;

            // death���� Ŭ������ ��ü �� �����Ѵ�.
            //Audio.clip = death;
            Audio.Play();

            // death �ִϸ��̼� Ʈ���Ÿ� �����Ѵ�.
            anim.SetTrigger("death");
            isStop = true; // update������ �̵��� �����Ѵ�            
            boxCol.enabled = false; // �׾��� ������ �ٴ����� �������� ���� collider�� ���ش�.
            rigid.gravityScale = 1; // �߷°��� �����ν� �ڿ������� ��������.
            rigid.velocity = new Vector3(0, 3.5f, 0); // �ѿ� �¾��� ��� �ѹ� ���� ƨ��ٰ� �������� ������ ���� y������ �ӷ��� �ش�
            this.gameObject.layer = 0;;
            dropHeartItem();
            Destroy(gameObject, 2.0f); // 2�� �ڿ� ������Ʈ�� �ı��Ѵ�.

        }

        if(collision.gameObject.CompareTag("Wind"))
        {
            Speed = 3.0f;
        }

        // ������ �������� ���� ������ ���_����
        if (collision.gameObject.CompareTag("Player") && isTapeItem == true)
        {
            //GameManager.instance.isInvincibilityTime = true;

            anim.SetTrigger("death");
            isStop = true; // update������ �̵��� �����Ѵ�            
            boxCol.enabled = false; // �׾��� ������ �ٴ����� �������� ���� collider�� ���ش�.
            rigid.gravityScale = 1; // �߷°��� �����ν� �ڿ������� ��������.
            Destroy(gameObject, 2.0f); // 2�� �ڿ� ������Ʈ�� �ı��Ѵ�.

            isTapeItem = false;
            tapeItem.isTaped = false;
        }
    }

    void dropHeartItem()
    {
        int random = Random.Range(1, 3);
        //Debug.Log(random);

        if (random == 2)
        {
            Instantiate(heartItem, this.gameObject.transform.position, this.gameObject.transform.rotation);
            heartItem.SetActive(true);
        }
    }

}
