using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;
    public int level = 1;
    public float timePlayed = 0f;
    public GameConfig config;

    private TMP_Text scoreText;
    private TMP_Text levelText;
    private TMP_Text timeText;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        timePlayed += Time.deltaTime;

        if (timeText != null)
        {
            timeText.text = "Time: " + Mathf.FloorToInt(timePlayed) + "s";
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Game")
        {
            scoreText = GameObject.Find("ScoreText")?.GetComponent<TMP_Text>();
            levelText = GameObject.Find("LevelText")?.GetComponent<TMP_Text>();
            timeText = GameObject.Find("TimeText")?.GetComponent<TMP_Text>();

            if (scoreText != null) scoreText.text = "Score: " + score;
            if (levelText != null) levelText.text = "Level: " + level;
            if (timeText != null) timeText.text = "Time: " + Mathf.FloorToInt(timePlayed) + "s";
        }
    }
}