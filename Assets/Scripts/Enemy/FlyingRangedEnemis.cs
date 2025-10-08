using UnityEngine;

public class FlyingRangedEnemis : MonoBehaviour
{
    [Header("Detection Zone")]
    [SerializeField] private Vector2 detectionOffset = new Vector2(0, -2f);
    [SerializeField] private Vector2 detectionSize = new Vector2(8f, 6f);

    [Header("Attack Zone (vùng vàng để xác định tấn công)")]
    [SerializeField] private Vector2 attackOffset = new Vector2(1f, 0);
    [SerializeField] private Vector2 attackSize = new Vector2(4f, 3f); // vùng vàng, bạn điều chỉnh tùy ý

    [Header("Attack")]
    [SerializeField] private float attackCooldown;
    [SerializeField] private Transform bulletPoint;
    [SerializeField] private GameObject[] bullets;
    private float cooldownTimer = Mathf.Infinity;

    [Header("Movement")]
    [SerializeField] private float normalSpeed = 2f;
    [SerializeField] private float chaseSpeed = 4f;

    [Header("Player Layer")]
    [SerializeField] private LayerMask playerLayer;

    private Transform playerTarget;
    private Animator anim;
    private EnemyPatrol enemyPatrol;
    private bool isChasingPlayer = false;
    private float initialHeight;
    private bool isAttacking = false;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        enemyPatrol = GetComponent<EnemyPatrol>();
        initialHeight = transform.position.y;
    }

    private void Update()
    {
        if (PauseController.IsGamePaused) return;
        cooldownTimer += Time.deltaTime;

        if (PlayerInDetectionZone())
        {
            if (!isChasingPlayer)
            {
                enemyPatrol.SetMovement(false);
                isChasingPlayer = true;
            }

            if (PlayerInDetectionZone())
            {
                if (!isChasingPlayer)
                {
                    enemyPatrol.SetMovement(false);
                    isChasingPlayer = true;
                }

                if (playerTarget != null)
                {
                    // Lật hướng (giữ lại nếu bạn muốn quay mặt đúng hướng)
                    float dirX = playerTarget.position.x - transform.position.x;
                    if (Mathf.Abs(dirX) > 0.1f)
                        transform.localScale = new Vector3(Mathf.Sign(dirX), 1, 1);

                    // Chỉ hạ độ cao để tiến gần player
                    float newY = Mathf.MoveTowards(transform.position.y, playerTarget.position.y, chaseSpeed * Time.deltaTime);
                    transform.position = new Vector2(transform.position.x, newY);

                    // Tấn công nếu player nằm trong vùng vàng
                    if (PlayerInAttackZone() && cooldownTimer >= attackCooldown)
                    {
                        cooldownTimer = 0;
                        anim.SetTrigger("Ranged Attack");
                    }
                }
            }
        }
        else
        {
            if (isChasingPlayer)
            {
                enemyPatrol.SetMovement(true);
                isChasingPlayer = false;
            }

            // Bay về độ cao ban đầu
            float yDiff = transform.position.y - initialHeight;
            if (Mathf.Abs(yDiff) > 0.05f)
            {
                float newY = Mathf.MoveTowards(transform.position.y, initialHeight, normalSpeed * Time.deltaTime);
                transform.position = new Vector2(transform.position.x, newY);
            }
        }
    }

    private bool PlayerInDetectionZone()
    {
        Vector2 boxCenter = (Vector2)transform.position + detectionOffset;
        Collider2D hit = Physics2D.OverlapBox(boxCenter, detectionSize, 0, playerLayer);

        if (hit != null)
        {
            playerTarget = hit.transform;
            return true;
        }

        playerTarget = null;
        return false;
    }

    private bool PlayerInAttackZone()
    {
        Vector2 boxCenter = (Vector2)transform.position + GetFlippedAttackOffset();
        Collider2D hit = Physics2D.OverlapBox(boxCenter, attackSize, 0, playerLayer);
        return hit != null;
    }

    private Vector2 GetFlippedAttackOffset()
    {
        float facing = Mathf.Sign(transform.localScale.x);
        return new Vector2(attackOffset.x * facing, attackOffset.y);
    }

    private void RangedAttack()
    {
        if (PauseController.IsGamePaused) return;
        int bulletIndex = FindBullet();
        EnemyProjectile projectile = bullets[bulletIndex].GetComponent<EnemyProjectile>();

        bullets[bulletIndex].transform.position = bulletPoint.position;

        Vector3 scale = bullets[bulletIndex].transform.localScale;
        scale.x = transform.localScale.x;
        bullets[bulletIndex].transform.localScale = scale;

        projectile.ActivateProjectile();
        projectile.SetDirection(transform.localScale.x);
    }

    private int FindBullet()
    {
        for (int i = 0; i < bullets.Length; i++)
        {
            if (!bullets[i].activeInHierarchy)
                return i;
        }
        return 0;
    }

    public void DisableMovement()
    {
        if (enemyPatrol != null)
            enemyPatrol.SetMovement(false); 

    }

    public void EnableMovement()
    {
        if (enemyPatrol != null && !PlayerInAttackZone())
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

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube((Vector2)transform.position + detectionOffset, detectionSize);

        Gizmos.color = Color.yellow;
        float facing = Application.isPlaying ? Mathf.Sign(transform.localScale.x) : 1f;
        Vector2 offset = new Vector2(attackOffset.x * facing, attackOffset.y);
        Gizmos.DrawWireCube((Vector2)transform.position + offset, attackSize);
    }
}
