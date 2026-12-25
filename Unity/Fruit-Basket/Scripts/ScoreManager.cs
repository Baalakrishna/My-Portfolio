using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public int score = 0;
    public int misses = 0;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI missText;

    void Awake()
    {
        if (instance == null)
            instance = this;

        UpdateUI();
    }

    public void AddScore()
    {
        score++;
        UpdateUI();
    }

    public void AddMiss()
    {
        misses++;
        UpdateUI();
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        missText.text = "Misses: " + misses;
    }
}
