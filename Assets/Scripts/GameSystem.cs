using TMPro;
using UnityEngine;

public class GameSystem : MonoBehaviour
{
    public static GameSystem Instance;

    [Header("UI References")]
    [SerializeField] private TMP_Text scoreHUDText; // Score yang ada di bagian atas pas game dimulai
    [SerializeField] private TMP_Text[] scoreTexts; // Score yang ada di panel win lose
    [SerializeField] private GameObject winPanel, losePanel;

    [Header("Enemy")]
    [SerializeField] private Transform enemies;

    private int totalScore;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        totalScore = 0;

        if (scoreHUDText != null)
            scoreHUDText.text = "score : " + totalScore;
    }

    private void Update()
    {
        CheckWinGame();
    }

    private void CheckWinGame()
    {
        if (enemies.childCount == 0)
        {
            EndGame(true);
        }
    }

    public void UpdateScore(int addScore)
    {
        totalScore += addScore;

        if (scoreTexts != null && scoreHUDText != null)
        {
            foreach (var scoreText in scoreTexts)
            {
                scoreText.text = "score level " + totalScore;
            }

            scoreHUDText.text = "score : " + totalScore;
        }
    }

    public void EndGame(bool isWin)
    {
        Time.timeScale = 0f;

        if (isWin)
            winPanel.SetActive(true);
        else
            losePanel.SetActive(true);
    }
}
