using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class StartTouchYJ : MonoBehaviour
{
    public GameObject startPanel;

    void Update()
    {
        if(Input.GetMouseButtonDown(0) || Input.touchCount > 0)
        {
            if (!EventSystem.current.IsPointerOverGameObject())
            {
                startPanel.gameObject.SetActive(true);
            }

        }
    }
    public void StartGame()
    {
        startPanel.gameObject.SetActive(true);
    }
}
