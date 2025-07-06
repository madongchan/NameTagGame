using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HurWaterCon : MonoBehaviour
{
    private Rigidbody2D rigid;
    float speed;
    private Camera cam;
    Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        speed = Random.Range(6.0f, 8.0f);
        cam = UnityEngine.Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        var player = GameObject.FindWithTag("Player");
        if (Vector3.Distance(player.transform.position, this.transform.position) < 1f)
        {
            anim.SetTrigger("explode");
            Destroy(gameObject, 0.4f);
            rigid.velocity = new Vector2(0, 0);
        }
        else
        {
            rigid.velocity = new Vector2(-speed, 0);
        }
    }
    private void LateUpdate()
    {
        Vector3 viewPos = cam.WorldToViewportPoint(transform.position);
        if (viewPos.x <= 0 || viewPos.x >= 1)
        {
            gameObject.SetActive(false);
        }
    }
}
