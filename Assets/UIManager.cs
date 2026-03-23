using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TMP_Text playerNameText;

    void Start()
    {
        playerNameText.text = "Player: " + GameData.PlayerName;
    }
}