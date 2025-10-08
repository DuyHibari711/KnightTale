using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeEnemis : MonoBehaviour
{
    [Header("Collider")]
    [SerializeField] private float colliderDistance;
    [SerializeField] private BoxCollider2D boxCollider;

    [Header("Attack")]
    [SerializeField] private float attackColldown;
    [SerializeField] private float range;
    [SerializeField] private int damage;
    private float cooldownTimer = Mathf.Infinity;

    [Header("Player Layer")]
    [SerializeField] private LayerMask playerLayer;
    

    private Animator anim;
    private Health playerHealth;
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
                anim.SetTrigger("Melee Attack");
            }
        }

        if (enemyPatrol != null)
            enemyPatrol.enabled = !PlayerInShight();

    }
    // Vùng phát hiện Player và tấn công
    private bool PlayerInShight()
    {
        RaycastHit2D hit = Physics2D.BoxCast(boxCollider.bounds.center 
            + transform.right * range * transform.localScale.x * colliderDistance,
            new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z),
            0, Vector2.left, 0, playerLayer);

        if (hit.collider != null)
            playerHealth = hit.transform.GetComponent<Health>();

        return hit.collider != null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(boxCollider.bounds.center + transform.right * range * transform.localScale.x * colliderDistance,
            new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z));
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
    private void DamagePlayer()
    {
        if (PauseController.IsGamePaused) return;
        if (PlayerInShight())
        {
            playerHealth.TakeDamage(damage);
        }
    }

}