using UnityEngine;

public class SkillBoss4 : MonoBehaviour
{
    [Header("Detection Zone (để phát hiện người chơi)")]
    [SerializeField] private Vector2 detectionOffset = new Vector2(0, -2f);
    [SerializeField] private Vector2 detectionSize = new Vector2(8f, 6f);

    [Header("Attack Zone (vừa xác định vừa gây damage)")]
    [SerializeField] private Vector2 attackOffset = new Vector2(1f, 0);
    [SerializeField] private Vector2 attackSize = new Vector2(2f, 2f);

    [Header("Attack")]
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private int damage = 1;
    private float cooldownTimer = Mathf.Infinity;

    [Header("Movement parameters")]
    [SerializeField] private float normalSpeed = 2f;
    [SerializeField] private float chaseSpeed = 6f;

    [Header("Player Layer")]
    [SerializeField] private LayerMask playerLayer;

    private Animator anim;
    private Transform playerTarget;
    private EnemyPatrol enemyPatrol;

    private bool isChasingPlayer = false;
    private float initialHeight;
    private bool isAttacking = false;
    private bool justSpawned = true;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        enemyPatrol = GetComponent<EnemyPatrol>();
        initialHeight = transform.position.y;

        anim.Play("SkillAppear");
    }

    private void Start()
    {
        Invoke(nameof(SetIdle), 0.5f); // Thời gian delay chuyển sang Idle sau khi xuất hiện
    }

    private void SetIdle()
    {
        anim.SetTrigger("Idle");
        justSpawned = false;
    }

    private void Update()
    {
        if (PauseController.IsGamePaused || justSpawned) return;

        cooldownTimer += Time.deltaTime;

        if (PlayerInDetectionZone())
        {
            if (!isChasingPlayer)
            {
                enemyPatrol.SetMovement(false);
                isChasingPlayer = true;
            }

            if (playerTarget != null)
            {
                float directionToPlayer = playerTarget.position.x - transform.position.x;

                if (Mathf.Abs(directionToPlayer) > 0.1f)
                {
                    transform.localScale = new Vector3(
                        directionToPlayer < 0 ? -1 : 1, 1, 1);
                }

                if (!PlayerInAttackZone())
                {
                    Vector2 direction = (playerTarget.position - transform.position).normalized;
                    transform.position += (Vector3)direction * chaseSpeed * Time.deltaTime;
                }
                else
                {
                    if (cooldownTimer >= attackCooldown)
                    {
                        cooldownTimer = 0;
                        anim.SetTrigger("Melee Attack");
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

            // Bay về lại độ cao ban đầu nếu bị lệch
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

    private Vector2 GetFlippedAttackOffset()
    {
        float facing = Mathf.Sign(transform.localScale.x);
        return new Vector2(attackOffset.x * facing, attackOffset.y);
    }

    private bool PlayerInAttackZone()
    {
        Vector2 boxCenter = (Vector2)transform.position + GetFlippedAttackOffset();
        Collider2D hit = Physics2D.OverlapBox(boxCenter, attackSize, 0, playerLayer);
        return hit != null;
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

    private void DamagePlayer()
    {
        if (PauseController.IsGamePaused) return;

        Vector2 boxCenter = (Vector2)transform.position + GetFlippedAttackOffset();
        Collider2D hit = Physics2D.OverlapBox(boxCenter, attackSize, 0, playerLayer);

        if (hit != null)
        {
            Health health = hit.GetComponent<Health>();
            if (health != null)
                health.TakeDamage(damage);
        }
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
