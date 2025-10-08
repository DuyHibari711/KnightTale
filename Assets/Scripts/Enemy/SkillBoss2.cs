using UnityEngine;

public class SkillBoss2 : MonoBehaviour
{
    [Header("Cài đặt kỹ năng")]
    [SerializeField] private int damage = 10;
    [SerializeField] private float fallSpeed = 15f;
    [SerializeField] private float groundOffset = 0f; // chỉnh vị trí mặt đất nếu cần
    [SerializeField] private float activeTimeAfterLand = 2f; // tồn tại sau khi rơi xuống

    private Collider2D skillCollider;
    private Vector3 targetPosition;
    private bool hasLanded = false;
    private float timer = 0f;

    private void Awake()
    {
        skillCollider = GetComponent<Collider2D>();
        skillCollider.enabled = false; // ẩn collider khi khởi tạo
        gameObject.SetActive(false); // ẩn object nếu cần
    }

    private void OnEnable()
    {
        hasLanded = false;
        timer = 0f;
        skillCollider.enabled = false;

        // targetPosition đã được thiết lập khi được kích hoạt
    }

    private void Update()
    {
        if (!hasLanded)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, fallSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPosition) <= 0.05f)
            {
                transform.position = targetPosition;
                hasLanded = true;
                skillCollider.enabled = true;
                TriggerDamage();
            }
        }
        else
        {
            timer += Time.deltaTime;
            if (timer >= activeTimeAfterLand)
            {
                gameObject.SetActive(false); // tắt kỹ năng sau thời gian tồn tại
            }
        }
    }

    public void SetTarget(Vector3 target)
    {
        targetPosition = new Vector3(target.x, target.y + groundOffset, target.z);
    }

    private void TriggerDamage()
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
                    player.TakeDamage(damage);

                if (controller != null)
                {
                    Vector2 direction = (hits[i].transform.position - transform.position).normalized;
                    Vector2 knockback = new Vector2(direction.x * 12f, 12f);
                    controller.ApplyKnockback(knockback, 0.3f);
                }
            }
        }
    }
}
