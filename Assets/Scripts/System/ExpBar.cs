using UnityEngine;
using UnityEngine.UI;

public class ExpBar : MonoBehaviour
{
    [SerializeField] private Image expBarCurrent; // Phải là Image có Image Type: Filled, Fill Origin: Left
    [SerializeField] private float lerpSpeed = 5f;

    private Exp playerExp;

    private void Start()
    {
        playerExp = Exp.instance;

        if (playerExp == null)
        {
            Debug.LogError("Player EXP instance not found!");
        }

        // Reset thanh về 0 ban đầu
        if (expBarCurrent != null)
            expBarCurrent.fillAmount = 0f;
    }

    private void Update()
    {
        if (playerExp == null || playerExp.expToNextLevel <= 0 || expBarCurrent == null) return;

        // Tính tỷ lệ EXP hiện tại
        float targetFill = (float)playerExp.currentExp / playerExp.expToNextLevel;

        // Làm mượt bằng Lerp
        expBarCurrent.fillAmount = Mathf.Lerp(expBarCurrent.fillAmount, targetFill, lerpSpeed * Time.deltaTime);
    }
}
