using UnityEngine;

public class Boss4 : MonoBehaviour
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

    [Header("Skill Points")]
    [SerializeField] private GameObject pointFront;
    [SerializeField] private GameObject pointBack;

    [Header("Skill Prefabs")]
    [SerializeField] private GameObject skillBoss4Prefab;

    private float meleeTimer = Mathf.Infinity;
    private float rangedTimer = Mathf.Infinity;
    private Transform targetPlayerTransform;
    private bool isAttacking = false;

    private Animator anim;
    private EnemyPatrol enemyPatrol;
    private Health playerHealth;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        enemyPatrol = GetComponentInParent<EnemyPatrol>();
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
                StartAttack();
                anim.SetTrigger("Melee Attack");
            }
        }
        else if (PlayerInRangedRange())
        {
            if (rangedTimer >= rangedCooldown)
            {
                rangedTimer = 0;
                StartAttack();
                anim.SetTrigger("Ranged Attack");
            }
        }

        if (enemyPatrol != null)
            enemyPatrol.enabled = !PlayerInMeleeRange() && !PlayerInRangedRange();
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

    public void CastSkillBoss4()
    {
        if (PauseController.IsGamePaused) return;

        // Triệu hồi prefab tại điểm pointFront
        Vector3 spawnPositionFront = pointFront.transform.position;
        GameObject skillFront = Instantiate(skillBoss4Prefab, spawnPositionFront, Quaternion.identity);
        Vector3 scaleFront = skillFront.transform.localScale;
        scaleFront.x = transform.localScale.x > 0 ? Mathf.Abs(scaleFront.x) : -Mathf.Abs(scaleFront.x);
        skillFront.transform.localScale = scaleFront;

        // Triệu hồi prefab tại điểm pointBack
        Vector3 spawnPositionBack = pointBack.transform.position;
        GameObject skillBack = Instantiate(skillBoss4Prefab, spawnPositionBack, Quaternion.identity);
        Vector3 scaleBack = skillBack.transform.localScale;
        scaleBack.x = transform.localScale.x > 0 ? Mathf.Abs(scaleBack.x) : -Mathf.Abs(scaleBack.x);
        skillBack.transform.localScale = scaleBack;
    }


    // Gọi từ Animation Event
    public void StartAttack()
    {
        isAttacking = true;
        if (enemyPatrol != null)
            enemyPatrol.SetMovement(false);
    }

    public void EndAttack()
    {
        isAttacking = false;
        if (enemyPatrol != null)
            enemyPatrol.SetMovement(true);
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

    private void OnDrawGizmos()
    {
        if (boxCollider == null) return;

        Gizmos.color = Color.red;
        Vector2 meleeCenter = boxCollider.bounds.center + transform.right * meleeRange * transform.localScale.x * colliderDistance;
        Vector3 meleeSize = new Vector3(boxCollider.bounds.size.x * meleeRange, boxCollider.bounds.size.y, boxCollider.bounds.size.z);
        Gizmos.DrawWireCube(meleeCenter, meleeSize);

        Gizmos.color = Color.blue;
        Vector2 rangedCenter = boxCollider.bounds.center;
        Vector3 rangedSize = new Vector3(boxCollider.bounds.size.x * rangedRange * 2, boxCollider.bounds.size.y, boxCollider.bounds.size.z);
        Gizmos.DrawWireCube(rangedCenter, rangedSize);
    }
}
