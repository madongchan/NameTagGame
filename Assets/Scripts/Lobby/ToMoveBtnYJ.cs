using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToMoveBtnYJ : MonoBehaviour
{
    public Transform player;
    public float Speed;


    public void movePlayerInLobby()
    {
        player.position += Vector3.right * Speed;
    }
}
