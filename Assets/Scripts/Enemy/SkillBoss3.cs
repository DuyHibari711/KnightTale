using UnityEngine;

public class SkillBoss3 : MonoBehaviour
{
    [Header("Cài đặt kỹ năng")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private int damage = 15;

    private float timer = 0f;
    private float direction;
    private Rigidbody2D rb;
    private Animator anim;
    private bool hasExploded = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if (hasExploded) return;

        timer += Time.deltaTime;
        if (timer >= lifetime)
        {
            Explode();
        }
    }

    public void Launch(float dir)
    {
        direction = dir;
        rb.velocity = new Vector2(speed * direction, 0f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasExploded) return;

        if (collision.CompareTag("Player"))
        {
            Health player = collision.GetComponent<Health>();
            PlayerController controller = collision.GetComponent<PlayerController>();

            if (player != null)
                player.TakeDamage(damage);

            if (controller != null)
            {
                Vector2 knockback = new Vector2(direction * 12f, 12f);
                controller.ApplyKnockback(knockback, 0.3f);
            }

            Explode();
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Explode();
        }
    }

    private void Explode()
    {
        hasExploded = true;
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;
        GetComponent<Collider2D>().enabled = false;

        if (anim != null)
            anim.SetTrigger("Explode");
    }

    // Gọi từ animation event cuối hiệu ứng nổ
    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}
