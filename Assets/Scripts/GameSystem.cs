using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameSystem : MonoBehaviour
{
    public static GameSystem Instance;

    [Header("MainMenu UI")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Gameplay UI")]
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

        if (scoreTexts != null && scoreHUDText != null)
        {
            foreach (var scoreText in scoreTexts)
            {
                scoreText.text = "score level " + totalScore;
            }

            scoreHUDText.text = "score : " + totalScore;
        }

        SetupAudioSliders();

    }

    private void Update()
    {
        CheckWinGame();
    }

    private void SetupAudioSliders()
    {
        if (AudioManager.instance == null) 
            return;

        if (bgmSlider != null)
        {
            bgmSlider.value = AudioManager.instance.GetBGMVolume();
            bgmSlider.onValueChanged.AddListener(AudioManager.instance.SetBGMVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = AudioManager.instance.GetSFXVolume();
            sfxSlider.onValueChanged.AddListener(AudioManager.instance.SetSFXVolume);
        }
    }

    public void CheckPauseGame(bool isPaused)
    {
        if (isPaused)
            Time.timeScale = 0f;
        else
            Time.timeScale = 1f;
    }

    public void StartGame()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void RestartGame()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        SceneManager.LoadSceneAsync(currentSceneIndex);
        Time.timeScale = 1f;
    }

    public void MainMenu()
    {
        SceneManager.LoadSceneAsync(0);
        Time.timeScale = 1f;
    }

    private void CheckWinGame()
    {
        if (enemies != null)
        {
            if (enemies.childCount == 0)
            {
                EndGame(true);
            }
        }
    }

    public void NextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        SceneManager.LoadSceneAsync(currentSceneIndex + 1);
        Time.timeScale = 1f;
    }

    public void ExitGame()
    {
        Debug.Log("Exit game");
        Application.Quit();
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
