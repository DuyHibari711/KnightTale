using UnityEngine;

public class BulletPlayer : MonoBehaviour
{
    public float damage = 10f;   // Damage của viên đạn, có thể gán khác nhau khi tạo

    public float speed = 10f;    // Tốc độ di chuyển của đạn
    public float lifetime = 3f;  // Thời gian tồn tại của đạn trước khi bị huỷ

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // Tự động huỷ đạn sau lifetime giây để tránh tồn đọng
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        // Di chuyển đạn theo hướng phải (bạn có thể thay đổi tuỳ ý)
        rb.velocity = transform.right * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Nếu đụng vào enemy có HealthEnemy thì gây sát thương
        HealthEnemy enemy = collision.GetComponent<HealthEnemy>();
        if (enemy != null)
        {
            enemy.TakeDamageEnemy(damage);
            Destroy(gameObject);  // Huỷ đạn sau khi gây sát thương
        }
        else
        {
            // Nếu va chạm với vật khác (tường, vật cản) cũng huỷ đạn
            if (!collision.isTrigger)
            {
                Destroy(gameObject);
            }
        }
    }
}
