using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// หน้า Settings: ปรับเสียงเพลงกับเสียงประกอบ
// ในเกม กด M (หรือ Esc) เพื่อเปิด/ปิด เกมจะหยุดระหว่างเปิด
public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TMP_Text musicValue;
    [SerializeField] private TMP_Text sfxValue;
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text continueLabel;
    [SerializeField] private Button menuButton;
    [SerializeField] private GameObject inGameHint;
    [SerializeField] private Button closeButton;

    [Tooltip("ติ๊กเมื่ออยู่ในฉากเกม: กด M เปิดได้ หยุดเกม และมีปุ่มกลับเมนู")]
    [SerializeField] private bool inGame = true;

    public static bool IsOpen { get; private set; }

    private float previousTimeScale = 1f;

    private void Awake()
    {
        musicSlider.minValue = sfxSlider.minValue = 0f;
        musicSlider.maxValue = sfxSlider.maxValue = 1f;

        musicSlider.SetValueWithoutNotify(SoundManager.MusicVolume);
        sfxSlider.SetValueWithoutNotify(SoundManager.SfxVolume);
        UpdateLabels();

        musicSlider.onValueChanged.AddListener(OnMusicChanged);
        sfxSlider.onValueChanged.AddListener(OnSfxChanged);
        continueButton.onClick.AddListener(Close);
        if (closeButton != null) closeButton.onClick.AddListener(Close);
        menuButton.onClick.AddListener(ReturnToMenu);

        // ในหน้าเมนู ปุ่มแรกคือ "BACK" และไม่มีปุ่มกลับเมนู
        continueLabel.text = inGame ? "CONTINUE" : "BACK";
        menuButton.gameObject.SetActive(inGame);
        if (inGameHint != null) inGameHint.SetActive(inGame);
        if (!inGame)   // ปุ่มเดียว ย้ายไปไว้ตรงกลาง
            ((RectTransform)continueButton.transform).anchoredPosition =
                new Vector2(0f, ((RectTransform)continueButton.transform).anchoredPosition.y);

        panel.SetActive(false);
        IsOpen = false;
    }

    private void Update()
    {
        if (!inGame || Keyboard.current == null) return;

        bool toggle = Keyboard.current.mKey.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame;
        if (!toggle) return;

        if (panel.activeSelf) Close();
        else Open();
    }

    // เรียกได้ทั้งจากปุ่ม M/Esc ปุ่มเฟือง และปุ่ม SETTINGS ในหน้าเมนู
    public void Open()
    {
        if (panel.activeSelf) return;
        // ในเกม เปิดได้เฉพาะตอนยังเล่นอยู่ (ไม่ใช่หลังแพ้หรือชนะ)
        if (inGame && (GameManager.Instance == null || !GameManager.Instance.IsPlaying)) return;
        if (inGame)
        {
            previousTimeScale = Time.timeScale;   // อาจเป็น 0 ถ้าเปิดระหว่างเลือกการ์ดเลเวลอัป
            Time.timeScale = 0f;
        }
        panel.SetActive(true);
        IsOpen = true;
        SoundManager.Play(Sfx.Click);
    }

    public void Close()
    {
        if (!panel.activeSelf) return;
        panel.SetActive(false);
        IsOpen = false;
        if (inGame) Time.timeScale = previousTimeScale;
        SoundManager.Play(Sfx.Click);
    }

    private void ReturnToMenu()
    {
        SoundManager.Play(Sfx.Click);
        IsOpen = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneNames.MainMenu);
    }

    private void OnMusicChanged(float value)
    {
        SoundManager.MusicVolume = value;
        UpdateLabels();
    }

    private void OnSfxChanged(float value)
    {
        SoundManager.SfxVolume = value;
        UpdateLabels();
        SoundManager.Play(Sfx.Gem);   // ให้ได้ยินความดังใหม่ทันที
    }

    private void UpdateLabels()
    {
        musicValue.text = $"{Mathf.RoundToInt(musicSlider.value * 100)}%";
        sfxValue.text = $"{Mathf.RoundToInt(sfxSlider.value * 100)}%";
    }

    private void OnDestroy()
    {
        IsOpen = false;
    }
}
