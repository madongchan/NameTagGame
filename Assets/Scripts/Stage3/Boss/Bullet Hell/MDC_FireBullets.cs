using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_FireBullets : MonoBehaviour
{
    private MDC_BulletPool bulletInstance;
    [SerializeField]
    private int bulletsAmount = 8;
    [SerializeField]
    private float startAngle = 360f, endAngle = 0;
    private float delayTime = 0.2f;
    private Vector2 bulletMoveDirection;
    [Range(-100, 100)]
    public int rotationSpeed = 35;
    private void Start()
    {
        bulletInstance = GameObject.Find("BulletPool").GetComponent<MDC_BulletPool>();
    }
    private void Update()
    {
        //if (보스가 물뿌리기 패턴때만 실행되게 끔)
        //{
        if (delayTime <= 0) Fire();
        delayTime -= Time.deltaTime;
        //}
    }
    private void Fire()
    {
        float anleStep = (endAngle - startAngle) / bulletsAmount;
        float angle = startAngle;

        for (int i = 0; i < bulletsAmount; i++)
        {
            float bulDirX = transform.position.x + Mathf.Sin((angle * Mathf.PI) / 180f);
            float bulDirY = transform.position.y + Mathf.Cos((angle * Mathf.PI) / 180f);

            Vector3 bulMoveVector = new Vector3(bulDirX, bulDirY, 0f);
            Vector2 bulDir = (bulMoveVector - transform.position).normalized;

            GameObject bul = bulletInstance.GetBullet();
            bul.transform.position = transform.position;
            bul.transform.rotation = transform.rotation;
            bul.SetActive(true);
            bul.GetComponent<MDC_BossBullet>().SetMoveDirection(bulDir);
            bul.GetComponent<MDC_BossBullet>().SetRotationDirection(180f - angle);

            startAngle += (Time.deltaTime + Time.deltaTime) * rotationSpeed;
            endAngle += (Time.deltaTime + Time.deltaTime) * rotationSpeed;
            angle += anleStep;
        }
        delayTime = 0.3f;
    }
}
