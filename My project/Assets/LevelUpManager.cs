using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpManager : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button[] optionButtons;
    [SerializeField] private TMP_Text[] optionLabels;
    [SerializeField] private Image[] optionIcons;
    [SerializeField] private GameObject player;

    private Weapon[] weapons;
    private int pendingLevelUps;

    private void Start()
    {
        weapons = player.GetComponents<Weapon>();   // อาวุธทุกชิ้นบน Player
        panel.SetActive(false);
    }

    public void RequestLevelUp()
    {
        pendingLevelUps++;
        if (!panel.activeSelf) Show();
    }

    private void Show()
    {
        List<Weapon> choices = new List<Weapon>();
        foreach (Weapon w in weapons)
            if (!w.IsMaxed) choices.Add(w);

        if (choices.Count == 0) { pendingLevelUps = 0; return; }

        Shuffle(choices);

        for (int i = 0; i < optionButtons.Length; i++)
        {
            bool hasChoice = i < choices.Count;
            optionButtons[i].gameObject.SetActive(hasChoice);
            if (!hasChoice) continue;

            Weapon w = choices[i];
            optionLabels[i].text = w.GetUpgradeText();
            if (optionIcons != null && i < optionIcons.Length && optionIcons[i] != null)
            {
                optionIcons[i].sprite = w.Icon;
                optionIcons[i].enabled = w.Icon != null;
            }
            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() => Choose(w));
        }

        panel.SetActive(true);
        Time.timeScale = 0f;   // หยุดเกมระหว่างเลือก
    }

    private void Choose(Weapon w)
    {
        if (w.IsOwned) w.LevelUp();
        else w.Unlock();
        SoundManager.Play(Sfx.Select);

        pendingLevelUps--;
        panel.SetActive(false);
        Time.timeScale = 1f;

        if (pendingLevelUps > 0) Show();
    }

    private static void Shuffle(List<Weapon> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}