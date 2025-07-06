using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class nicknameSettingYJ : MonoBehaviour
{
    public InputField inputNickname;
    public GameObject setNickname;
    public Button gameStart;
    public moveToLobbyYJ toLobby;
    public void Save()
    {
        PlayerPrefs.SetString("Name", inputNickname.text);
        toLobby.moveToOpening();

    }

    public void deleteAll()
    {
        PlayerPrefs.DeleteAll();
        Save();
    }

    private void Update()
    {
        inputNickname.onValueChanged.AddListener(
    (word) => inputNickname.text = Regex.Replace(word, @"[^0-9a-zA-Z가-힣ㄱ-ㅎ]", ""));

    }
}