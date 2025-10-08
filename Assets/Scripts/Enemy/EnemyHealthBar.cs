using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private HealthEnemy healthEnemy;
    [SerializeField] private Image totalHealthBar;
    [SerializeField] private Image currentHealthBar;
    [SerializeField] private float lerpSpeed = 5f;

    private void Start()
    {
        totalHealthBar.fillAmount = 1f;
        currentHealthBar.fillAmount = 1f;
    }

    private void Update()
    {
        // Cập nhật fillAmount như bạn đang làm
        if (healthEnemy == null) return;

        float targetFill = healthEnemy.currentHealth / healthEnemy.startingHealth;
        currentHealthBar.fillAmount = Mathf.Lerp(currentHealthBar.fillAmount, targetFill, lerpSpeed * Time.deltaTime);

        // Reset scale để không bị lật theo enemy
        transform.localScale = new Vector3(1, 1, 1);
    }
}
