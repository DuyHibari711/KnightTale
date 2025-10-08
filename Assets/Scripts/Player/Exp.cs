using UnityEngine;

public class Exp : MonoBehaviour
{
    public static Exp instance;

    public int currentExp = 0;
    public int currentLevel = 1;
    public int expToNextLevel;

    [SerializeField] private int baseExp = 30;     
    [SerializeField] private int increment = 5;
    [SerializeField] public int skillPoints = 0;


    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        expToNextLevel = CalculateExpForLevel(currentLevel);
    }
    //Hệ thống cộng kinh nghiệm
    public void AddExp(int amount)
    {
        currentExp += amount;
        Debug.Log($"Gained EXP: {amount} | Total: {currentExp}");

        while (currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel;
            currentLevel++;
            expToNextLevel = CalculateExpForLevel(currentLevel);

            Debug.Log($"Level Up! New Level: {currentLevel}");
            skillPoints++;  
            Debug.Log($"You gained a skill point! Total: {skillPoints}");
            if (PlayerController.instance != null)
                PlayerController.instance.IncreaseStats(currentLevel);
        }
    }

    public int CalculateExpForLevel(int level)
    {
        // EXP tăng theo: baseExp + increment * (level - 1) * level / 2
        int totalIncrement = increment * (level - 1) * level / 2;
        return baseExp + totalIncrement;
    }
}
