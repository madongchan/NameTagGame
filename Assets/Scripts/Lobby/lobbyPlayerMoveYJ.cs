using UnityEngine;
using System.Collections;

public class lobbyPlayerMoveYJ : MonoBehaviour
{

    public float speed = 800.0f;
    private Vector3 target;
    private Vector3 toDirection;

    void Start()
    {
        target = transform.position;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {            
            toDirection = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            target.x = transform.position.x;

        }
        if (Input.touchCount > 0)
        {

            toDirection = Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position);
            target.x = transform.position.x;
        }
        target = new Vector3(target.x+10, transform.position.y, 0);
        //transform.position = Vector3.MoveTowards(transform.position, target,speed * Time.deltaTime);
        
    }
}