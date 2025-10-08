using UnityEngine;

public class SkillBoss : MonoBehaviour
{
    [Header("Cài đặt kỹ năng")]
    [SerializeField] private int damage = 10;
    [SerializeField] private float activeTime = 2f;

    private Collider2D skillCollider;
    private float timer;

    private void Awake()
    {
        skillCollider = GetComponent<Collider2D>();
        skillCollider.enabled = false; // Tắt collider lúc đầu
    }

    private void OnEnable()
    {
        timer = 0f;
        skillCollider.enabled = true; // Bật collider khi kích hoạt
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= activeTime)
        {
            gameObject.SetActive(false); // Tắt sau thời gian tồn tại
        }
    }

    public void TriggerDamage()
    {
        Collider2D[] hits = new Collider2D[10];
        int hitCount = Physics2D.OverlapCollider(skillCollider, new ContactFilter2D().NoFilter(), hits);

        for (int i = 0; i < hitCount; i++)
        {
            if (hits[i] != null && hits[i].CompareTag("Player"))
            {
                Health player = hits[i].GetComponent<Health>();
                PlayerController controller = hits[i].GetComponent<PlayerController>();

                if (player != null)
                {
                    player.TakeDamage(damage);
                }

                if (controller != null)
                {
                    Vector2 direction = (hits[i].transform.position - transform.position).normalized;
                    Vector2 knockback = new Vector2(direction.x * 15f, 12f); // chỉnh lực nếu cần
                    controller.ApplyKnockback(knockback, 0.3f);
                    Debug.Log("Knockback: " + knockback);
                }
            }
        }
    }
}
