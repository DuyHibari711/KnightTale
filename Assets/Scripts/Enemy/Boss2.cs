using UnityEngine;

public class Boss2 : MonoBehaviour
{
    [Header("Common Settings")]
    [SerializeField] private BoxCollider2D boxCollider;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private float meleeRange = 1f;
    [SerializeField] private float rangedRange = 5f;
    [SerializeField] private float colliderDistance = 1f;

    [Header("Attack Settings")]
    [SerializeField] private float meleeCooldown = 2f;
    [SerializeField] private float rangedCooldown = 5f;
    [SerializeField] private int meleeDamage = 10;

    [Header("Ranged Attack")]
    [SerializeField] private GameObject pointFront;
    [SerializeField] private GameObject skillFront;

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
        Vector2 boxCenter = boxCollider.bounds.center + transform.right * rangedRange * transform.localScale.x * colliderDistance;
        Vector3 boxSize = new Vector3(boxCollider.bounds.size.x * rangedRange, boxCollider.bounds.size.y, boxCollider.bounds.size.z);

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

        // Đặt skill lên trời phía trên pointFront rồi rơi xuống
        skillFront.transform.position = pointFront.transform.position + Vector3.up * 10f;

        // Kích hoạt skill lại
        skillFront.SetActive(false);
        skillFront.SetActive(true);

        // Gửi vị trí rơi cho skill
        SkillBoss2 skill = skillFront.GetComponent<SkillBoss2>();
        if (skill != null)
        {
            skill.SetTarget(pointFront.transform.position);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector2 meleeCenter = boxCollider.bounds.center + transform.right * meleeRange * transform.localScale.x * colliderDistance;
        Vector3 meleeSize = new Vector3(boxCollider.bounds.size.x * meleeRange, boxCollider.bounds.size.y, boxCollider.bounds.size.z);
        Gizmos.DrawWireCube(meleeCenter, meleeSize);

        Gizmos.color = Color.blue;
        Vector2 rangedCenter = boxCollider.bounds.center + transform.right * rangedRange * transform.localScale.x * colliderDistance;
        Vector3 rangedSize = new Vector3(boxCollider.bounds.size.x * rangedRange, boxCollider.bounds.size.y, boxCollider.bounds.size.z);
        Gizmos.DrawWireCube(rangedCenter, rangedSize);
    }

    public void StartAttack()
    {
        isAttacking = true;
        if (enemyPatrol != null) enemyPatrol.SetMovement(false);
    }

    public void EndAttack()
    {
        isAttacking = false;
        if (enemyPatrol != null) enemyPatrol.SetMovement(true);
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
}
