using UnityEngine;

public class EnemyProjectile : RangedDamageEnemy
{
    [Header("Cài đặt chung")]
    [SerializeField] private float resetTime;
    [SerializeField] private ProjectileType projectileType = ProjectileType.Arc;

    [Header("Thông số bắn thẳng")]
    [SerializeField] private StraightProjectileStats straightStats;

    [Header("Thông số bắn vòng cung")]
    [SerializeField] private ArcProjectileStats arcStats;

    [System.Serializable]
    public struct StraightProjectileStats
    {
        public float gravityScale;
        public float mass;
        public float speed;
    }

    [System.Serializable]
    public struct ArcProjectileStats
    {
        public float gravityScale;
        public float mass;
        public Vector2 force;
    }


    private float lifeTime;
    private bool exploding = false;
    private AudioManager audioManager;

    private CircleCollider2D circleCollider;
    private Animator anim;
    private bool hit;
    private Rigidbody2D rb;

    public enum ProjectileType
    {
        Straight,
        Arc
    }

    private void Awake()
    {
        anim = GetComponent<Animator>();
        circleCollider = GetComponent<CircleCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    public void SetDirection(float _direction)
    {
        gameObject.SetActive(true);
        rb.velocity = Vector2.zero;

        switch (projectileType)
        {
            case ProjectileType.Straight:
                rb.gravityScale = straightStats.gravityScale;
                rb.mass = straightStats.mass;
                rb.velocity = new Vector2(_direction * straightStats.speed, 0f);
                break;

            case ProjectileType.Arc:
                rb.gravityScale = arcStats.gravityScale;
                rb.mass = arcStats.mass;
                rb.velocity = new Vector2(_direction * arcStats.force.x, arcStats.force.y);
                break;
        }
    }

    public void ActivateProjectile()
    {
        hit = false;
        exploding = false;
        lifeTime = 0;
        gameObject.SetActive(true);

        rb.constraints = RigidbodyConstraints2D.None;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.velocity = Vector2.zero;

        circleCollider.enabled = true;
    }

    private void Update()
    {
        if (hit)
        {
            lifeTime += Time.deltaTime;
            if (lifeTime > resetTime && !exploding)
            {
                exploding = true;
                if (anim != null)
                {
                    anim.SetTrigger("Explode");
                }          
            }
            return;
        }

        lifeTime += Time.deltaTime;
        if (lifeTime > resetTime)
            Deactivate();
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (exploding) return;

        if (collision.CompareTag("Player"))
        {
            rb.velocity = Vector2.zero;
            rb.gravityScale = 0;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;

            hit = true;
            exploding = true;

            base.OnTriggerEnter2D(collision);

            if (anim != null) 
            {
                audioManager.PlaySFXExolode();
                anim.SetTrigger("Explode");
            }
            else
                Deactivate();
        }
        else if (collision.CompareTag("Ground") || collision.CompareTag("ForeGround"))
        {
            rb.velocity = Vector2.zero;
            rb.gravityScale = 0;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;

            hit = true;
        }
    }

    private void Deactivate()
    {
        gameObject.SetActive(false);
        exploding = false;
    }
}
