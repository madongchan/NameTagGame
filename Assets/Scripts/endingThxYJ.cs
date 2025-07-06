using UnityEngine;

public class endingThxYJ : MonoBehaviour
{
    public GameObject targetPosition;
    public GameObject targetPositionFin;
    WinEnddingYJ enddingcs;
    private void Start()
    {
        enddingcs = transform.parent.GetComponent<WinEnddingYJ>();
    }

    void Update()
    {
        if (enddingcs.isTimeToCredit)
        {
            transform.position = Vector3.MoveTowards(gameObject.transform.position, targetPosition.transform.position, 7.3f);
        }
        if(enddingcs.istap)
        {
            transform.position = Vector3.MoveTowards(gameObject.transform.position, targetPositionFin.transform.position, 7.3f);
        }
        
    }
}
