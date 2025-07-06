using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_BulletPool : MonoBehaviour
{
    [SerializeField]
    private GameObject pooledBullet;
    public Sprite puple, yellow;
    private bool notEnoughBulletsInPool = true;

    private List<GameObject> bullets;
    private void Start()
    {
        bullets = new List<GameObject>();
    }
    public GameObject GetBullet()
    {
        if (bullets.Count > 0)
        {
            for (int i = 0; i < bullets.Count; i++)
            {
                if (!bullets[i].activeInHierarchy)
                {
                    return bullets[i];
                }
            }
        }
        if (notEnoughBulletsInPool)
        {
            GameObject bul = Instantiate(pooledBullet);
            if (bullets.Count % 2 == 0)
            {
                bul.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().sprite = puple;
            }
            else
            {
                bul.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().sprite = yellow;
            }
            bul.name = "Bullet_" + (bullets.Count + 1);
            bul.transform.parent = this.transform;
            bul.SetActive(false);
            bullets.Add(bul);
            return bul;
        }
        return null;
    }
}
