using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_BounceDustMove : MonoBehaviour
{
    private float speed;
    private Rigidbody2D rb;
    private CircleCollider2D boxCol;
    Vector3 LastVelocity;
    public GameObject dustSprite;
    [SerializeField] Sprite dustdeadImage;
    private MDC_3StageBossMove bossScript;
    private GameObject target, origin;
    private bool dustdead = false;

    private void Awake()
    {
        target = GameObject.Find("DustVector");
        origin = GameObject.Find("DustSpownPosition");
    }
    private void OnEnable()
    {
        //Invoke("Destroy", 10f);
    }
    private void Start()
    {
        bossScript = GameObject.Find("3StageBoss").GetComponent<MDC_3StageBossMove>();
        rb = this.gameObject.GetComponent<Rigidbody2D>();
        boxCol = GetComponent<CircleCollider2D>();
        StartCoroutine("dustStartMove");
    }
    private void Update()
    {
        LastVelocity = rb.velocity;
        dustSprite.transform.Rotate(0, 0, -Time.deltaTime * 75f, Space.Self);
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        var speed = LastVelocity.magnitude;
        var direction = Vector3.Reflect(LastVelocity.normalized, other.contacts[0].normal);
        rb.velocity = direction * Mathf.Max(speed, 0);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        //*먼지덩이가 물총 맞아서 죽음
        if (other.CompareTag("FireBall") && !dustdead)
        {
            dustdead = true;
            dustSprite.gameObject.layer = 0;
            dustSprite.transform.rotation = Quaternion.Euler(0, 0, 0);
            boxCol.isTrigger = true;
            dustSprite.GetComponent<SpriteRenderer>().sprite = dustdeadImage;
            rb.gravityScale = 1;
            rb.velocity = new Vector3(0, 5f, 0);
            bossScript.dustNum--;
            Destroy(gameObject, 10f);
        }
    }
    IEnumerator dustStartMove()
    {
        yield return new WaitForSeconds(0.05f);
        Vector2 dir = new Vector2(target.transform.localPosition.x - origin.transform.localPosition.x, 
            target.transform.localPosition.y + origin.transform.localPosition.y);
        rb.AddForce(dir * 200.0f);
    }
    private void Destroy()
    {
        Destroy(gameObject);

    }
    private void OnDisable()
    {
        CancelInvoke();
    }
}
