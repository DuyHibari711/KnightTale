using UnityEngine;

public class RangedEnemy : MonoBehaviour
{
    [Header("Collider")]
    [SerializeField] private float colliderDistance;
    [SerializeField] private BoxCollider2D boxCollider;

    [Header("Attack")]
    [SerializeField] private float attackColldown;
    [SerializeField] private float range;
    [SerializeField] private int damage;
    private float cooldownTimer = Mathf.Infinity;

    [Header("Ranged Attack")]
    [SerializeField] private Transform bulletpoint;
    [SerializeField] private GameObject[] bullets;

    [Header("Player Layer")]
    [SerializeField] private LayerMask playerLayer;

    private Animator anim;
    private EnemyPatrol enemyPatrol;
    private bool isAttacking = false;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        enemyPatrol = GetComponentInParent<EnemyPatrol>();
    }

    private void Update()
    {
        if (PauseController.IsGamePaused) return;
        cooldownTimer += Time.deltaTime;

        if (PlayerInShight())
        {
            if (cooldownTimer >= attackColldown)
            {
                cooldownTimer = 0;
                anim.SetTrigger("Ranged Attack");
            }
        }

        if (enemyPatrol != null)
            enemyPatrol.enabled = !PlayerInShight();
    }

    private void RangedAttack()
    {
        if (PauseController.IsGamePaused) return;
        cooldownTimer = 0;
        int bulletIndex = FindBullet();

        EnemyProjectile projectile = bullets[bulletIndex].GetComponent<EnemyProjectile>();

        // Đặt vị trí và xoay boom
        bullets[bulletIndex].transform.position = bulletpoint.position;
        Vector3 scale = bullets[bulletIndex].transform.localScale;
        scale.x = transform.localScale.x;
        bullets[bulletIndex].transform.localScale = scale;

        // Kích hoạt boom và reset trạng thái
        projectile.ActivateProjectile();

        // Ném boom theo hướng goblin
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
        if (enemyPatrol != null && !PlayerInShight())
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
    private bool PlayerInShight()
    {
        RaycastHit2D hit = Physics2D.BoxCast(boxCollider.bounds.center + transform.right * range * transform.localScale.x * colliderDistance,
            new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z),
            0, Vector2.left, 0, playerLayer);


        return hit.collider != null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(boxCollider.bounds.center + transform.right * range * transform.localScale.x * colliderDistance,
            new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z));
    }


}
