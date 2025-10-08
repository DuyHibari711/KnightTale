using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;

    [Header("Collider")]
    [SerializeField] private float colliderDistance;
    [SerializeField] private BoxCollider2D boxCollider;

    [Header("Moving")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;

    [Header("Attack")]
    [SerializeField] public int damage;
    [SerializeField] private float range;

    [Header("Enemy Layer")]
    [SerializeField] private LayerMask enemyLayer;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;

    [Header("Skill Points")]
    public Transform firePoint;    // kéo thả điểm bắn đạn
    public Transform summonPoint;  // kéo thả điểm summon
    public Transform buffPoint;    // kéo thả điểm buff (có thể chính là player transform)

    private HealthEnemy enemyHealth;
    private Health playerHealth;   
    private Animator animator;
    private bool isGrounded;
    private bool canDoubleJump;
    public float groundCheckRadius = 0.2f;
    private Rigidbody2D rb;
    public bool canAttackInput;
    public bool inputAttack;
    private bool isKnockbacking = false;
    private float knockbackTimer = 0f;
    Vector2 checkpoint;
    private AudioManager audioManager;


    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        playerHealth = GetComponent<Health>();
        instance = this;
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseController.IsGamePaused) 
        {
            rb.velocity = Vector2.zero;
            return;
        }
        if (isKnockbacking)
        {
            knockbackTimer -= Time.deltaTime;
            if (knockbackTimer <= 0f)
                isKnockbacking = false;

            return; // Không xử lý input khi đang bị knockback
        }

        HandleMovement();
        HandleJump();
        UpdateAnimation();
        Attack();
    }

    //Di chuyển và lật nhân vật khi đi sang trái, phải
    private void HandleMovement()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        if (moveInput > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0) transform.localScale = new Vector3(-1, 1, 1);
        if (Mathf.Abs(moveInput) > 0.1f && isGrounded)
        {
                audioManager.PlaySFXRun(); 
        }
    }


    //Nhảy và giới hạn chỉ nhảy khi chạm đất
    private void HandleJump()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            Jump();
            canDoubleJump = true;
        }
        else if (canDoubleJump && Input.GetButtonDown("Jump"))
        {
            Jump();
            canDoubleJump = false;
        }
    }
    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        audioManager.PlaySFXJump();
    }

    //Tấn công
    public void Attack()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            if (canAttackInput)
            {
                inputAttack = true;
                canAttackInput = false;
                audioManager.PlaySFXAttack();
            }
            else
            {
                return;
            }
        }
    }
    public void InputManager()
    {
        if (!canAttackInput)
        {
            canAttackInput = true;
        }
        else
        {
            canAttackInput = false;
        }
    }
    private bool EnemyInShight()
    {
        RaycastHit2D hit = Physics2D.BoxCast(boxCollider.bounds.center + transform.right * range * transform.localScale.x * colliderDistance,
            new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z),
            0, Vector2.left, 0, enemyLayer);

        if (hit.collider != null)
            enemyHealth = hit.transform.GetComponent<HealthEnemy>();

        return hit.collider != null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(boxCollider.bounds.center + transform.right * range * transform.localScale.x * colliderDistance,
            new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z));
    }

    public void DamageEnemy()
    {
        if (EnemyInShight() && enemyHealth != null)
        {
            enemyHealth.TakeDamageEnemy(damage);
        }    
    }

    public void IncreaseStats(int level)
    {
        int bonusDamage = Mathf.FloorToInt((level - 1) / 10f) + 1;
        int bonusDef = Mathf.FloorToInt((level - 2) / 2f);
        if (bonusDef < 0) bonusDef = 0;
        int bonusHP = 3 + ((level - 1) / 10) * 3; ; // hoặc áp dụng công thức tuỳ ý bạn, ví dụ mỗi 2 level +10 HP

        damage += bonusDamage;

        if (playerHealth != null)
        {
            playerHealth.SetDefense(bonusDef);
            playerHealth.AddHealth(bonusHP);  // 🆕 Tăng máu ở đây
        }

        Debug.Log($"Level {level}: +{bonusDamage} Dame, +{bonusDef} DEF, +{bonusHP} HP");
    }




    public void ApplyKnockback(Vector2 force, float duration)
    {
        rb.velocity = Vector2.zero;
        rb.AddForce(force, ForceMode2D.Impulse);
        isKnockbacking = true;
        knockbackTimer = duration;
    }


    //Animation
    private void UpdateAnimation()
    {
        bool isRunning = Mathf.Abs(rb.velocity.x) > 0.1f;
        bool isJumping = !isGrounded;
        animator.SetBool("isRunning", isRunning);
        animator.SetBool("isJumping", isJumping);
    }

    public int FacingDirection => (int)Mathf.Sign(transform.localScale.x);

    // Dùng kỹ năng với object có sẵn (1 object duy nhất cho mỗi skill)
    public ObjectPooler skillPooler; // Kéo pool tương ứng vào trong Inspector

    public void UseSkill(string skillID, int facingDir)
    {
        animator.SetTrigger("Skill");

        // Tạo tạm thời tại firePoint để kiểm tra
        Transform tempPoint = firePoint;
        GameObject prefab = SkillManager.Instance.GetSkillPrefab(skillID);

        if (prefab != null)
        {
            if (prefab.GetComponent<SummonSkill>() != null)
                tempPoint = summonPoint;
            else if (prefab.GetComponent<SkillBuff>() != null)
                tempPoint = buffPoint;
        }

        // Lấy skill từ pool tại đúng vị trí
        GameObject skillInstance = ObjectPooler.Instance.GetSkill(skillID, tempPoint.position, Quaternion.identity);
        if (skillInstance == null) return;

        // Lật hướng
        Vector3 scale = skillInstance.transform.localScale;
        scale.x = Mathf.Sign(facingDir);
        skillInstance.transform.localScale = scale;

        Debug.Log($"[UseSkill] Spawned skillID {skillID} from pool at {tempPoint.position}");

        // Kích hoạt hành vi
        if (skillInstance.TryGetComponent(out SkillBullet bullet)) bullet.SetDirection(facingDir);
        else if (skillInstance.TryGetComponent(out SkillAOE aoe)) { /* xử lý */ }
        else if (skillInstance.TryGetComponent(out SummonSkill summon)) summon.ActivateProjectile();
        else if (skillInstance.TryGetComponent(out SkillBuff buff)) buff.Activate(this);
    }




}