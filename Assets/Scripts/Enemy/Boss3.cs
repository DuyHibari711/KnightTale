using UnityEngine;

public class Boss3 : MonoBehaviour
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
    [SerializeField] private float dropAmount = 0.2f; // độ cao hạ xuống

    [Header("Ranged Attack")]
    [SerializeField] private GameObject pointFront;
    [SerializeField] private GameObject skillFront;

    private Vector3 originalPosition;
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
        originalPosition = transform.position;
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
                transform.position = new Vector3(transform.position.x, originalPosition.y - dropAmount, transform.position.z);
            }
        }
        else
        {
            transform.position = new Vector3(transform.position.x, originalPosition.y, transform.position.z);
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

    // G?i t? Animation Event
    private void MeleeAttack()
    {
        if (PauseController.IsGamePaused) return;
        if (PlayerInMeleeRange())
            playerHealth.TakeDamage(meleeDamage);
    }

    // G?i t? Animation Event
    private void CastSkill()
    {
        if (PauseController.IsGamePaused) return;

        // T?o skill m?i t?i pointFront
        GameObject newSkill = Instantiate(skillFront, pointFront.transform.position, Quaternion.identity);
        SkillBoss3 skill = newSkill.GetComponent<SkillBoss3>();
        if (skill != null)
        {
            float direction = transform.localScale.x >= 0 ? 1f : -1f;
            skill.Launch(direction);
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
        if (enemyPatrol != null && (!PlayerInRangedRange() || PlayerInMeleeRange()))
            enemyPatrol.SetMovement(true);
    }
}
