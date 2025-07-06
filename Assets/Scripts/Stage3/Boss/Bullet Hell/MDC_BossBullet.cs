using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_BossBullet : MonoBehaviour
{
    private Vector2 moveDirection;
    private float rotationDirection;
    private float moveSpeed;
    public GameObject spriteimage;

    private void OnEnable()
    {
        Invoke("Destroy", 5f);
    }
    private void Start()
    {
        moveSpeed = 10f;
    }
    private void Update()
    {
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime);
        spriteimage.gameObject.transform.rotation = Quaternion.Euler(0, 0, rotationDirection);
    }
    public void SetMoveDirection(Vector2 movedir)
    {
        moveDirection = movedir;
    }
    public void SetRotationDirection(float rotationdir)
    {
        rotationDirection = rotationdir;
    }
    private void Destroy()
    {
        gameObject.SetActive(false);
    }
    private void OnDisable()
    {
        CancelInvoke();
    }
}
