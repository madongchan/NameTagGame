using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class moveToLobbyYJ : MonoBehaviour
{
    public void moveToLobby()
    {
        SceneManager.LoadScene("LobbyRoom");
    }
    public void moveToOpening()
    {
        SceneManager.LoadScene("OpeningCutScene");
    }
}
