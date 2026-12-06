using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerExperience playerExperience;
    [SerializeField] private Slider hpBar;
    [SerializeField] private Slider xpBar;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text levelText;

    private void Update()
    {
        hpBar.value = (float)playerHealth.CurrentHp / playerHealth.MaxHp;
        xpBar.value = (float)playerExperience.CurrentXp / playerExperience.XpToNext;
        levelText.text = $"Lv {playerExperience.Level}";

        float remaining = Mathf.Max(0f, GameManager.Instance.SurvivalTime - GameManager.Instance.Elapsed);
        int minutes = (int)(remaining / 60);
        int seconds = (int)(remaining % 60);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}