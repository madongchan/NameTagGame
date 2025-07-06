using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public class blinkScoreYJ : MonoBehaviour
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
            yield return new WaitForSecondsRealtime(.8f);
            blinkedText.text = "탭해서 다음 스테이지로...";
            yield return new WaitForSecondsRealtime(.8f);
        }
    }
}
