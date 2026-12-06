using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// หน้าเมนูหลัก: Play / Settings / How to Play
public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button howToPlayButton;
    [SerializeField] private SettingsMenu settings;
    [SerializeField] private GameObject howToPlayPanel;
    [SerializeField] private Button howToPlayBackButton;

    private void Awake()
    {
        Time.timeScale = 1f;
        playButton.onClick.AddListener(Play);
        settingsButton.onClick.AddListener(settings.Open);
        howToPlayButton.onClick.AddListener(() => ShowHowToPlay(true));
        howToPlayBackButton.onClick.AddListener(() => ShowHowToPlay(false));
        howToPlayPanel.SetActive(false);
    }

    private void Play()
    {
        SoundManager.Play(Sfx.Select);
        SceneManager.LoadScene(SceneNames.Game);
    }

    private void ShowHowToPlay(bool show)
    {
        SoundManager.Play(Sfx.Click);
        howToPlayPanel.SetActive(show);
    }
}
