using UnityEngine;

public class SkillBullet : RangedDamage
{
    /* ---------- CÀI ĐẶT CHUNG ---------- */
    [Header("Cài đặt chung")]
    [SerializeField] public string skillID;
    [SerializeField] private float resetTime = 3f;   // Thời gian sống (giống EnemyProjectile)
    [SerializeField] private float speed = 12f;  // Tốc độ bay thẳng
    [SerializeField] public float cooldown = 0f;

    /* ---------- BIẾN NỘI BỘ ---------- */
    private float lifeTime;            // Bộ đếm thời gian (tên giống EnemyProjectile)
    private bool exploding = false;   // Đang phát nổ?
    private bool hit;                 // Đã va chạm?

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private Animator anim;

    /* ---------- UNITY ---------- */
    private void Awake()
    {
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    /* ---------- API GỌI TỪ BÊN NGOÀI ---------- */
    public void SetDirection(int facingDir)          // Giữ tên Hàm giống EnemyProjectile
    {
        gameObject.SetActive(true);

        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.velocity = new Vector2(facingDir * speed, 0f);
    }

    public void ActivateProjectile()                 // Giữ tên giống EnemyProjectile
    {
        hit = false;
        exploding = false;
        lifeTime = 0f;

        gameObject.SetActive(true);

        rb.velocity = Vector2.zero;
        boxCollider.enabled = true;
    }

    /* ---------- VÒNG ĐỜI ---------- */
    private void Update()
    {
        if (hit)
        {
            lifeTime += Time.deltaTime;

            if (lifeTime > resetTime && !exploding)
            {
                exploding = true;
                if (anim) anim.SetTrigger("Explode");
            }
            return;
        }

        lifeTime += Time.deltaTime;
        if (lifeTime > resetTime)
            Deactivate();
    }

    /* ---------- VA CHẠM ---------- */
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (exploding || collision.CompareTag("Player")) return;   // Không tự bắn trúng mình

        // Khóa rigidbody để đạn dừng lại
        rb.velocity = Vector2.zero;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;

        hit = true;
        exploding = true;

        base.OnTriggerEnter2D(collision);   // Gây dame nếu là Enemy

        if (anim)
            anim.SetTrigger("Explode");
        else
            Deactivate();
    }

    /* ---------- SỰ KIỆN ANIMATION ---------- */
    // Thêm Event cuối clip nổ, gọi hàm này
    public void OnExplosionEnd()
    {
        Deactivate();
    }

    /* ---------- TẮT ĐẠN ---------- */
    private void Deactivate()
    {
        gameObject.SetActive(false);
        exploding = false;
    }
}
