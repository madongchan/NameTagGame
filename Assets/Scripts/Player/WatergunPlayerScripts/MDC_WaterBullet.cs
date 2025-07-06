using UnityEngine;

public class MDC_WaterBullet : MonoBehaviour
{
    [SerializeField] private float speed;
    private float direction;
    private float lifetime;
    [SerializeField]
    private bool isPermitBulletMove;
    private Camera cam;
    private Animator anim;
    private BoxCollider2D boxCollider;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }
    void Start()
    {
        cam = UnityEngine.Camera.main;
        isPermitBulletMove = true;
    }
    private void Update()
    {
        if (isPermitBulletMove)
        {
            float movementSpeed = speed * Time.deltaTime * direction;
            transform.Translate(movementSpeed, 0, 0);

            lifetime += Time.deltaTime;
            if (lifetime > 5) gameObject.SetActive(false);
        }
        else
        {
            transform.Translate(0, 0, 0);
        }
    }
    private void LateUpdate()
    {
        Vector3 viewPos = cam.WorldToViewportPoint(transform.position);
        if (viewPos.x <= 0 || viewPos.x >= 1)
        {

            if (!GameObject.Find("MainCamera2"))
                gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        //총알이 플레이어나 땅이나 플랫폼과 닿아도 터지지 않게
        if (other.gameObject.layer != 3
            && other.gameObject.layer != 6
            && other.gameObject.layer != 8
            && other.gameObject.layer != 9
            && !other.gameObject.CompareTag("Ground")
            && !other.gameObject.CompareTag("bgCollider")
            && !other.gameObject.CompareTag("TimeTag")
            && !other.gameObject.CompareTag("startPos")
            && !other.gameObject.CompareTag("endPos")
            && !other.gameObject.CompareTag("Hurricane")
            && !other.gameObject.CompareTag("DustArea")
            && !other.gameObject.CompareTag("coatItem")
            && !other.gameObject.CompareTag("PickHeart")
            && !other.gameObject.CompareTag("Items")
            )
        {
            boxCollider.enabled = false;
            isPermitBulletMove = false;
            anim.SetTrigger("explode");
        }
    }
    public void SetDirection(float _direction)
    {
        lifetime = 0;
        direction = _direction;
        gameObject.SetActive(true);

        float localScaleX = transform.localScale.x;
        if (Mathf.Sign(localScaleX) != _direction)
            localScaleX = -localScaleX;

        transform.localScale = new Vector3(localScaleX, transform.localScale.y, transform.localScale.z);
    }
    private void Deactivate()
    {
        boxCollider.enabled = true;
        isPermitBulletMove = true;
        this.gameObject.SetActive(false);
    }
    private void SetisPermitBulletMove()
    {
        boxCollider.enabled = true;
        isPermitBulletMove = true;
    }
}