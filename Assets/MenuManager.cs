using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System;

public class MenuManager : MonoBehaviour
{
    public TMP_InputField inputName;

    public void StartGame()
    {
        // Lưu tên (Lab 1)
        GameData.PlayerName = inputName.text;
        GameManager.instance.score = UnityEngine.Random.Range(0, 200);

        // Chuyển scene
        SceneManager.LoadScene("Game");
    }
}