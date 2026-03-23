using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text highScoreText;

    int currentScore;
    int highScore;

    void Start()
    {
        // Lấy score hiện tại từ GameManager
        currentScore = GameManager.instance.score;

        // Load HighScore từ PlayerPrefs
        highScore = PlayerPrefs.GetInt("HighScore", 0);

        // Nếu score mới lớn hơn → cập nhật
        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save(); // lưu lại
        }

        // Hiển thị
        scoreText.text = "Score: " + currentScore;
        highScoreText.text = "HighScore: " + highScore;
    }
}