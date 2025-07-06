using UnityEngine;
using UnityEngine.UI;

public class a4ItemYJ : MonoBehaviour
{
    Animator animator;
    GameObject playerObj;

    private SpriteRenderer sprite;
    public const string SLAYER_9 = "A4Item";
    public const string SLAYER_0 = "To the Front";


    public AudioSource Audio;
    public AudioClip openSound;
    public AudioClip closeSound;
    bool isOnetIme = false;


    public Button skillB;
    public Button jumpB;

    private void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Audio.clip = openSound;
            Audio.Play();

            animator.SetBool("crashToA4", true);

            skillB.interactable = false;
            jumpB.interactable = false;
        }
    }
    private void FixedUpdate()
    {
        if ((animator.GetBool("crashToA4") == true) && (!isOnetIme))
            destroyA4Item();
    }

    void hidePlayer()
    {
        animator.SetBool("destroyA4", true);
        sprite.sortingLayerName = SLAYER_9;

    }
    void revealPlayer()
    {
        sprite.sortingLayerName = SLAYER_0;
    }
    void buttonInterac()
    {
        skillB.interactable = true;
        jumpB.interactable = true;
    }

    void proofAudio()
    {
        if (!isOnetIme)
        {
            Audio.clip = closeSound;
            Audio.Play();
            isOnetIme = true;
        }
    }

    void destroyA4Item()
    {
        if (GameManager.instance.hp <= 3)
            GameManager.instance.hp = 3;
        Invoke("hidePlayer", 0.5f);

        Invoke("revealPlayer", 1.7f);
        Invoke("buttonInterac", 1.6f);
        Invoke("proofAudio", 2.0f);
        Destroy(gameObject, 2.7f);
    }
}
