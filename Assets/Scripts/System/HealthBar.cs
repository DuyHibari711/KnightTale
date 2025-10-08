using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] public Health playerHealth;
    [SerializeField] private Image totalhealthBar;
    [SerializeField] private Image currenthealthBar;
    [SerializeField] private float lerpSpeed = 5f;

    private void Start()
    {
        totalhealthBar.fillAmount = 1f; 
        currenthealthBar.fillAmount = 1f; 
    }

    private void Update()
    {
        float targetFill = playerHealth.currentHealth / playerHealth.startingHealth;
        currenthealthBar.fillAmount = Mathf.Lerp(currenthealthBar.fillAmount, targetFill, lerpSpeed * Time.deltaTime);
    }
}
