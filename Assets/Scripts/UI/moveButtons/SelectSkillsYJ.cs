using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectSkillsYJ : MonoBehaviour
{
    public GameObject selectScreen;
    public Button skillBtn;

    private float clickTime; // Ŭ�� ���� �ð�
    public float minClickTime = 1; // �ּ� Ŭ���ð�
    public bool isClick; // Ŭ�� ������ �Ǵ�
    private bool isLongClick = false;
    private bool isShortClick = false;

    // �ִϸ��̼� ���
    public Animator anim;

    private void Start()
    {
        selectScreen.SetActive(false);
    }

    private void Update()
    {
        // Ŭ�� ���̶��
        if (isClick)
        {
            // Ŭ���ð� ����
            clickTime += Time.deltaTime;

            // �ð��� ǥ���� �ִ� ���� �ִϸ��̼� ���
            anim.SetBool("isClick", true);

            if (clickTime > 0.8f)
            {
                clickTime = 0;
                selectScreen.SetActive(true);
                //skillBtn.onClick.AddListener(ShowSelectScreen);
                Debug.Log("select skill");
                isLongClick = true;
            }
            else
                isLongClick = false;
        }
        // Ŭ�� ���� �ƴ϶��
        else
        {
            // Ŭ���ð� �ʱ�ȭ
            clickTime = 0;
            anim.Play("clicking", -1, 0f);
            anim.SetBool("isClick", false);
        }

        if (isShortClick && (!GameManager.instance.isJumpBtn))
        {

            GameManager.instance.isSkillBtn = true;
            isShortClick = false;
        }
    }

    public void ButtonClick()
    {
        isShortClick = true;
        
        if (isLongClick)
        {
            GameManager.instance.isSkillBtn = false; 
            isShortClick = false;
        }


    }

    // ��ư Ŭ���� �������� ��
    public void ButtonDown()
    {
        isClick = true;
    }

    // ��ư Ŭ���� ������ ��
    public void ButtonUp()
    {
        isClick = false;
        //isuseSkill = true;
    }
}
