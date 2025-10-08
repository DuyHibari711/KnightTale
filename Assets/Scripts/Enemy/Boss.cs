using UnityEngine;

public class Boss : MonoBehaviour
{
    [Header("Common Settings")]
    [SerializeField] private BoxCollider2D boxCollider;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private float meleeRange;
    [SerializeField] private float rangedRange;
    [SerializeField] private float colliderDistance;

    [Header("Attack Settings")]
    [SerializeField] private float meleeCooldown = 0f;
    [SerializeField] private float rangedCooldown = 0f;
    [SerializeField] private int meleeDamage;

    [Header("Ranged Attack")]
    [SerializeField] private GameObject pointFront;
    [SerializeField] private GameObject pointBack;
    [SerializeField] private GameObject skillFront;
    [SerializeField] private GameObject skillBack;

    [Header("Heal Settings")]
    [SerializeField] private float healAmount = 30f;
    [SerializeField] private float healCooldown = 10f;
    [SerializeField] private float healThreshold = 0.3f; 

    private float healTimer = Mathf.Infinity;
    private HealthEnemy healthEnemy;
    private float meleeTimer = Mathf.Infinity;
    private float rangedTimer = Mathf.Infinity;
    private float cooldownTimer = Mathf.Infinity;
    private Transform targetPlayerTransform;
    private bool isAttacking = false;


    private Animator anim;
    private EnemyPatrol enemyPatrol;
    private Health playerHealth;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        enemyPatrol = GetComponentInParent<EnemyPatrol>();
        healthEnemy = GetComponent<HealthEnemy>();
    }

    private void Update()
    {
        if (PauseController.IsGamePaused) return;
        meleeTimer += Time.deltaTime;
        rangedTimer += Time.deltaTime;
        
        if (PlayerInMeleeRange())
        {
            if (meleeTimer >= meleeCooldown)
            {
                meleeTimer = 0;
                StartAttack(); // 👈 Thêm dòng này
                anim.SetTrigger("Melee Attack");
            }
        }
        else if (PlayerInRangedRange())
        {
            if (rangedTimer >= rangedCooldown)
            {
                rangedTimer = 0;
                StartAttack(); // 👈 Thêm dòng này
                anim.SetTrigger("Ranged Attack");
            }
        }

        if (enemyPatrol != null)
            enemyPatrol.enabled = !PlayerInMeleeRange() && !PlayerInRangedRange();

        HandleHealing();
    }

    private bool PlayerInMeleeRange()
    {
        Vector2 boxCenter = boxCollider.bounds.center + transform.right * meleeRange * transform.localScale.x * colliderDistance;
        Vector3 boxSize = new Vector3(boxCollider.bounds.size.x * meleeRange, boxCollider.bounds.size.y, boxCollider.bounds.size.z);

        RaycastHit2D hit = Physics2D.BoxCast(boxCenter, boxSize, 0, Vector2.zero, 0, playerLayer);

        if (hit.collider != null)
        {
            playerHealth = hit.transform.GetComponent<Health>();
            return true;
        }

        return false;
    }

    private bool PlayerInRangedRange()
    {
        Vector2 boxCenter = boxCollider.bounds.center;
        Vector3 boxSize = new Vector3(boxCollider.bounds.size.x * rangedRange * 2, boxCollider.bounds.size.y, boxCollider.bounds.size.z);

        RaycastHit2D hit = Physics2D.BoxCast(boxCenter, boxSize, 0, Vector2.zero, 0, playerLayer);

        if (hit.collider != null)
        {
            playerHealth = hit.transform.GetComponent<Health>();
            targetPlayerTransform = hit.transform;

            return true;
        }

        return false;
    }


    // Gọi từ Animation Event
    private void MeleeAttack()
    {
        if (PauseController.IsGamePaused) return;
        if (PlayerInMeleeRange())
            playerHealth.TakeDamage(meleeDamage);
    }

    // Gọi từ Animation Event
    private void CastSkill()
    {
        if (PauseController.IsGamePaused) return;
        float direction = transform.localScale.x > 0 ? 1 : -1;

        // Đặt vị trí 2 skill
        skillFront.transform.position = pointFront.transform.position;
        skillBack.transform.position = pointBack.transform.position;

        // Giữ nguyên scale (nếu cần flip thì giữ lại đoạn dưới)
        Vector3 frontScale = skillFront.transform.localScale;
        Vector3 backScale = skillBack.transform.localScale;

        skillFront.transform.localScale = new Vector3(Mathf.Abs(frontScale.x) * -direction, frontScale.y, frontScale.z);
        skillBack.transform.localScale = new Vector3(Mathf.Abs(backScale.x) * direction, backScale.y, backScale.z);

        // 👉 Bật 1 trong 2 skill, tuỳ theo hướng player
        bool isPlayerInFront = false;

        if (targetPlayerTransform != null)
        {
            float playerDir = targetPlayerTransform.position.x - transform.position.x;
            isPlayerInFront = (playerDir * transform.localScale.x) > 0;
        }

        skillFront.SetActive(false);
        skillBack.SetActive(false);

        if (isPlayerInFront)
            skillFront.SetActive(true);
        else
            skillBack.SetActive(true);
    }



    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector2 meleeCenter = boxCollider.bounds.center + transform.right * meleeRange * transform.localScale.x * colliderDistance;
        Vector3 meleeSize = new Vector3(boxCollider.bounds.size.x * meleeRange, boxCollider.bounds.size.y, boxCollider.bounds.size.z);
        Gizmos.DrawWireCube(meleeCenter, meleeSize);

        Gizmos.color = Color.blue;
        Vector2 rangedCenter = boxCollider.bounds.center;
        Vector3 rangedSize = new Vector3(boxCollider.bounds.size.x * rangedRange * 2, boxCollider.bounds.size.y, boxCollider.bounds.size.z);
        Gizmos.DrawWireCube(rangedCenter, rangedSize);
    }

    public void DisableMovement()
    {
        if (enemyPatrol != null)
            enemyPatrol.SetMovement(false);

    }

    public void EnableMovement()
    {
        if (enemyPatrol != null && !PlayerInRangedRange() || enemyPatrol != null && PlayerInMeleeRange())
            enemyPatrol.SetMovement(true);
    }

    public void StartAttack()
    {
        isAttacking = true;
        enemyPatrol.SetMovement(false);
    }

    public void EndAttack()
    {
        isAttacking = false;
        enemyPatrol.SetMovement(true);
    }

    private void HandleHealing()
    {
        healTimer += Time.deltaTime;

        float healthPercent = healthEnemy.currentHealth / healthEnemy.startingHealth;

        if (healthPercent < healThreshold && healTimer >= healCooldown)
        {
            healTimer = 0f;
            healthEnemy.Heal(healAmount);
            anim.SetTrigger("Heal");
            Debug.Log("HP%: " + healthPercent + ", Timer: " + healTimer);
        }
    }
}