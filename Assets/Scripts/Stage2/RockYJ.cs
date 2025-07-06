using UnityEngine;

public class RockYJ : MonoBehaviour
{
    public float speed;

    coatingItemYJ Coating;

    tapeItemYJ followTape;

    private void Awake()
    {
        Destroy(gameObject, 10.0f);
    }
    void Update()
    {
        transform.Translate(Vector3.left * Time.deltaTime * speed);

        Coating = GameObject.Find("Coat").GetComponent<coatingItemYJ>();
        followTape = GameObject.Find("Tape").GetComponent<tapeItemYJ>();

        Destroy(gameObject, 5.0f);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject, 0.05f);
        }

        if (collision.gameObject.CompareTag("Player") && Coating.isCoated == true)
        {
            Destroy(gameObject, 0.05f);
        }

        if (collision.gameObject.CompareTag("Player") && followTape.isTaped == true)
        {
            Destroy(gameObject, 0.05f);
            followTape.isTaped = false;
        }
    }
}
