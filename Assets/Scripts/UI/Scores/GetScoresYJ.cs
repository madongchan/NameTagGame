using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GetScoresYJ : MonoBehaviour
{
    public TotalScoresYJ totalS;
    public GoalOfAllYJ isGoal;

    Rigidbody2D playerRb;

    private void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
    }
    private void Awake()
    {
        //totalItemS = PlayerPrefs.GetInt(KeyItemS, 0);
        ////totalStageS = PlayerPrefs.GetInt(KeyStgeS, 0);
    }
    private void Update()
    {
        if (isGoal.isBossGoal) totalS.stage = 200000;
        //itemScoreT.text = " " + itemS.ToString("0");
        // stageScoreT.text = " " + stageS.ToString("0");
    }

    private void OnTriggerEnter2D(Collider2D collision) //몇 개의 아이템과 충돌했는가
    {
        if (collision.CompareTag("heartItem")) totalS.item += 5000;
        else if (collision.CompareTag("tapeItem")) totalS.item += 15000;
        else if (collision.CompareTag("coatItem")) totalS.item += 50000;
        else if (collision.CompareTag("a4BoxItem")) totalS.item += 100000;

        if (collision.CompareTag("norGoal")) totalS.stage = 100000;
    }
}
