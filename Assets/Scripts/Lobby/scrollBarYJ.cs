using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class scrollBarYJ : MonoBehaviour
{
    private void OnEnable()
    {
        Invoke("Size", 0.01f);
    }

    void Size()
    {
        transform.GetComponent<Scrollbar>().size = 0.4f;
    }
}
