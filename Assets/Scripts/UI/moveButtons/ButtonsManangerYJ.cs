using UnityEngine;
using UnityEngine.UI;

public class ButtonsManangerYJ : MonoBehaviour
{
    public void LeftDown()
    {
        GameManager.instance.isLeftBtn = true;
    }
    public void LeftUp()
    {
        GameManager.instance.isLeftBtn = false;
    }
    public void RightDown()
    {
        GameManager.instance.isRightBtn = true;
    }
    public void RightUp()
    {
        GameManager.instance.isRightBtn = false;
    }
}
