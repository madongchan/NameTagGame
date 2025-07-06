using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class blinkToLobbyYJ : MonoBehaviour
{
    Text blinkedText;

    private void Start()
    {
        blinkedText = GetComponent<Text>();
        StartCoroutine(BlinkText());
    }
    public IEnumerator BlinkText()
    {
        while (true)
        {
            blinkedText.text = "";
            yield return new WaitForSeconds(.6f);
            blinkedText.text = "터치하면 로비룸으로...";
            yield return new WaitForSeconds(.6f);
        }
    }
}
