using UnityEngine;
using UnityEngine.UI;

public class ChangePlayerModeYJ : MonoBehaviour
{
    public void ChangeToWater()
    {
        Debug.Log("change to water");
        GameManager.instance.isWaterMod = true;

    }
    public void ChangeToFan()
    {
        Debug.Log("change to fan");
        GameManager.instance.isFanMod = true;
    }
    public void ChangeToColor()
    {
        Debug.Log("change to color");
        GameManager.instance.isColorMod = true;
    }
    public void ChangeToScissors()
    {
        Debug.Log("change to scissors");
        GameManager.instance.isScissorsMod = true;
    }
}
