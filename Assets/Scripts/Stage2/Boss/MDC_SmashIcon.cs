using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_SmashIcon : MonoBehaviour
{
    [Header("속도, 길이")]

    [SerializeField][Range(0f, 10f)] private float speed = 1f;
    [SerializeField][Range(0f, 10f)] private float length = 1f;

    private float runningTime = 0f;
    private float yPos = 0f;

    /// <summary>
    /// This function is called when the object becomes enabled and active.
    /// </summary>
    private void OnEnable()
    {
        gameObject.transform.position = new Vector3(7.5f, 11, 0);
    }

    /// <summary>
    /// This function is called every fixed framerate frame, if the MonoBehaviour is enabled.
    /// </summary>
    private void FixedUpdate()
    {
        runningTime += Time.deltaTime * speed;
        yPos = Mathf.Sin(runningTime) * length;
        this.transform.position = new Vector2(7.6f, 10.5f + yPos);
    }

}
