using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_TextData : MonoBehaviour
{

    public string[] open_text = new string[8];
    public string[] close_text = new string[8];

    [Header("Stage1_nor")]
    [Header("Stage1")]
    public string[] nor_1_text = new string[5];
    [Header("Stage1_boss")]
    public string[] boss_1_text = new string[5];
        
    [Header("Stage2_nor")]
    [Header("Stage2")]
    public string[] nor_2_text = new string[5];
    [Header("Stage2_boss")]
    public string[] boss_2_text = new string[5];
        
    [Header("Stage3_nor")]
    [Header("Stage3")]
    public string[] nor_3_text = new string[5];
    [Header("Stage3_boss")]
    public string[] boss_3_text = new string[5];
        
    [Header("Stage4_nor")]
    [Header("Stage4")]
    public string[] nor_4_text = new string[5];
    [Header("Stage4_boss")]
    public string[] boss_4_text = new string[5];
}
