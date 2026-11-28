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
    [SerializeField] private TMP_Text highscoreText; // Highscore yang bisa dipasang di HUD maupun panel win/lose
    [SerializeField] private GameObject winPanel, losePanel;

    [Header("Enemy")]
    [SerializeField] private Transform enemies;

    private int totalScore;
    private int highScore;
    private bool isGameOver;
    private const string HIGHSCORE_KEY = "HighScore";

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        CheckCurrentScene();

        Time.timeScale = 1f;
        isGameOver = false;
        totalScore = 0;

        // Ambil highscore yang tersimpan (default 0 jika belum ada)
        highScore = PlayerPrefs.GetInt(HIGHSCORE_KEY, 0);

        UpdateScoreUI();
        UpdateHighscoreUI();
        SetupAudioSliders();
    }

    private void Update()
    {
        if (!isGameOver)
        {
            CheckWinGame();
        }
    }

    private void CheckCurrentScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        switch (currentSceneIndex)
        {
            case 0:
                AudioManager.instance.StopBGM(BgmType.levelMain);
                AudioManager.instance.StopBGM(BgmType.levelBoss);

                AudioManager.instance.PlayBGM(BgmType.mainMenu);
                break;
            case 4:
                AudioManager.instance.StopBGM(BgmType.levelMain);

                AudioManager.instance.PlayBGM(BgmType.levelBoss);
                break;
            default:
                AudioManager.instance.StopBGM(BgmType.mainMenu);

                AudioManager.instance.PlayBGM(BgmType.levelMain);
                break;
        }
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
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void StartGame()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void RestartGame()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadSceneAsync(currentSceneIndex);
    }

    public void MainMenu()
    {
        SceneManager.LoadSceneAsync(0);
    }

    private void CheckWinGame()
    {
        if (enemies != null && enemies.childCount == 0)
        {
            EndGame(true);
        }
    }

    public void NextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadSceneAsync(currentSceneIndex + 1);
    }

    public void ExitGame()
    {
        Debug.Log("Exit game");
        Application.Quit();
    }

    public void UpdateScore(int addScore)
    {
        totalScore += addScore;
        UpdateScoreUI();

        // Cek apakah totalScore baru melebihi highScore sebelumnya
        if (totalScore > highScore)
        {
            highScore = totalScore;
            PlayerPrefs.SetInt(HIGHSCORE_KEY, highScore);
            PlayerPrefs.Save();
            UpdateHighscoreUI();
        }
    }

    private void UpdateScoreUI()
    {
        if (scoreTexts != null)
        {
            foreach (var scoreText in scoreTexts)
            {
                if (scoreText != null)
                    scoreText.text = "score level " + totalScore;
            }
        }

        if (scoreHUDText != null)
        {
            scoreHUDText.text = "score : " + totalScore;
        }
    }

    private void UpdateHighscoreUI()
    {
        if (highscoreText != null)
            highscoreText.text = "high score " + highScore;
    }

    public void EndGame(bool isWin)
    {
        isGameOver = true;
        Time.timeScale = 0f;

        if (isWin)
            winPanel.SetActive(true);
        else
            losePanel.SetActive(true);
    }
}