using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NJH_Hurricane : MonoBehaviour
{
    Vector3 pos; //������ġ
    float delta = 1.0f; // ��(��)�� �̵������� (x)�ִ밪
    float speed = 1.5f; // �̵��ӵ�

    // Start is called before the first frame update
    void Start()
    {
        pos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 v = pos;

        v.x += delta * Mathf.Sin(Time.time * speed);

        transform.position = v;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Wind"))
        {
            Destroy(this.gameObject);
        }
    }
}
