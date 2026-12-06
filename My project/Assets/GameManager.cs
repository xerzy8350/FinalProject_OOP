using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private float survivalTime = 300f;   // 5 นาที
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject winPanel;

    private float elapsed;
    private bool isPlaying = true;

    public float Elapsed => elapsed;
    public float SurvivalTime => survivalTime;
    public bool IsPlaying => isPlaying;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        gameOverPanel.SetActive(false);
        winPanel.SetActive(false);
    }

    private void Update()
    {
        if (!isPlaying) return;

        elapsed += Time.deltaTime;
        if (elapsed >= survivalTime) Win();
    }

    public void GameOver()
    {
        if (!isPlaying) return;
        isPlaying = false;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
        SoundManager.StopMusic();
        SoundManager.Play(Sfx.GameOver);
    }

    private void Win()
    {
        isPlaying = false;
        winPanel.SetActive(true);
        Time.timeScale = 0f;
        SoundManager.StopMusic();
        SoundManager.Play(Sfx.Win);
    }

    public void Restart()
    {
        SoundManager.Play(Sfx.Click);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        SoundManager.Play(Sfx.Click);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneNames.MainMenu);
    }
}