using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpperWire : MonoBehaviour
{
    public GameObject[] upperWire = new GameObject[3];
    public GameObject[] underWire = new GameObject[3];
    public GameObject[] leftWire = new GameObject[3];
    public GameObject[] rightWire = new GameObject[3];
    public GameObject[] smallWire = new GameObject[12];

    float randomXPos1;
    float randomXPos2;
    float randomYpos;
    float randomXSmallPos1;
    float randomXSmallPos2;
    float randomYSmallPos;

    int upperIndex;
    int underIndex;
    int leftIndex;
    int rightIndex;
    int smallIndex;

    // Start is called before the first frame update
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        if(BossHoleCon.wireOn == true)
        {
            BossHoleCon.wireOn = false;
            
            randomXPos1 = Random.Range(86.8f, 113.8f);
            randomXPos2 = Random.Range(85.8f, 114.7f);
            randomYpos = Random.Range(6.4f, -2.6f);
            randomXSmallPos1 = Random.Range(84.8f, 111.8f);
            randomXSmallPos2 = Random.Range(83.8f, 112.7f);
            randomYSmallPos = Random.Range(6.4f, -2.6f);
            if (randomXSmallPos1 == randomXPos1)
            {
                randomXSmallPos1 = Random.Range(84.8f, 111.8f);
            }

            if (randomXPos2 == randomXSmallPos2)
            {
                randomXSmallPos2 = Random.Range(83.8f, 112.7f);
            }

            if (randomYpos >= 1.9f)
            {
                randomYSmallPos = Random.Range(1.0f, -2.6f) - 0.5f;
            }
            else if (randomYpos < 1.9f)
            {
                randomYSmallPos = Random.Range(6.4f, 2.7f) + 0.5f;
            }

            upperIndex = Random.Range(0, upperWire.Length);
            underIndex = Random.Range(0, underWire.Length);
            leftIndex = Random.Range(0, leftWire.Length);
            rightIndex = Random.Range(0, rightWire.Length);

            smallIndex = Random.Range(0, smallWire.Length);
            if (upperIndex == smallIndex || underIndex == smallIndex || leftIndex == smallIndex || rightIndex == smallIndex)
            {
                smallIndex = Random.Range(0, smallWire.Length);
            }

            Vector2 upperPos = new Vector2(randomXPos1, 9.2f);
            Instantiate(upperWire[upperIndex], upperPos, upperWire[upperIndex].transform.rotation);

            Vector2 underPos = new Vector2(randomXPos2, -5.55f);
            Instantiate(underWire[underIndex], underPos, underWire[underIndex].transform.rotation);

            Vector2 leftPos = new Vector2(83.92f, randomYpos);
            Instantiate(leftWire[leftIndex], leftPos, leftWire[leftIndex].transform.rotation);

            Vector2 rightPos = new Vector2(116.05f, randomYpos);
            Instantiate(rightWire[rightIndex], rightPos, rightWire[rightIndex].transform.rotation);

            if (smallIndex == 0 || smallIndex == 1 || smallIndex == 2)
            {
                Vector2 smallPosUpper = new Vector2(randomXSmallPos1, 9.46f);
                Instantiate(smallWire[smallIndex], smallPosUpper, smallWire[smallIndex].transform.rotation);
            }
            else if (smallIndex == 3 || smallIndex == 4 || smallIndex == 5)
            {
                Vector2 smallPosUnder = new Vector2(randomXSmallPos2, -5.9f);
                Instantiate(smallWire[smallIndex], smallPosUnder, smallWire[smallIndex].transform.rotation);
            }
            else if (smallIndex == 6 || smallIndex == 7 || smallIndex == 8)
            {
                Vector2 smallPosLeft = new Vector2(83.77f, randomYSmallPos);
                Instantiate(smallWire[smallIndex], smallPosLeft, smallWire[smallIndex].transform.rotation);
            }
            else
            {
                Vector2 smallPosRight = new Vector2(116.23f, randomYSmallPos);
                Instantiate(smallWire[smallIndex], smallPosRight, smallWire[smallIndex].transform.rotation);
            }
        }
    }
}
