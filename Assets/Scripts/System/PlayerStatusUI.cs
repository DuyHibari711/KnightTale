using TMPro;
using UnityEngine;

public class PlayerStatusUI : MonoBehaviour
{
    [SerializeField] private TMP_Text textLevel;
    [SerializeField] private TMP_Text textHP;
    [SerializeField] private TMP_Text textExp;
    [SerializeField] private TMP_Text textDmg;
    [SerializeField] private TMP_Text textDef;

    private PlayerController playerController;
    private Health playerHealth;
    private Exp playerExp;

    private void Start()
    {
        playerController = PlayerController.instance;
        playerHealth = playerController.GetComponent<Health>();
        playerExp = Exp.instance;
    }

    private void Update()
    {
        if (playerController == null || playerHealth == null || playerExp == null)
            return;

        textLevel.text = playerExp.currentLevel.ToString();
        textHP.text = $"{Mathf.FloorToInt(playerHealth.currentHealth)}/{Mathf.FloorToInt(playerHealth.startingHealth)}";
        textExp.text = $"{playerExp.currentExp}/{playerExp.expToNextLevel}";
        textDmg.text = playerController.damage.ToString();
        textDef.text = playerHealth.def.ToString();
    }
}
