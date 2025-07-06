using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class blinkTextYJ : MonoBehaviour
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
            blinkedText.text = "게임을 시작하려면 터치하세요...";
            yield return new WaitForSeconds(.6f);
        }
    }
}
