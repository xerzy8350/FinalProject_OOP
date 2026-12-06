using UnityEngine;

public class PlayerExperience : MonoBehaviour
{
    [SerializeField] private LevelUpManager levelUpManager;

    private int level = 1;
    private int currentXp;
    private int xpToNext = 5;

    public int Level => level;
    public int CurrentXp => currentXp;
    public int XpToNext => xpToNext;

    public void AddXP(int amount)
    {
        currentXp += amount;

        while (currentXp >= xpToNext)
        {
            currentXp -= xpToNext;
            level++;
            xpToNext = Mathf.RoundToInt(xpToNext * 1.3f) + 2;
            levelUpManager.RequestLevelUp();
        }
    }
}