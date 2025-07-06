using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_JumpRange : MonoBehaviour
{
    public void OnActiveJumpAttackRange()
    {
        gameObject.SetActive(true);
    }
    public void OffActiveJumpAttackRange()
    {
        gameObject.SetActive(false);
    }
}
