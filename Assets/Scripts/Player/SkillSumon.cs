using UnityEngine;

/// <summary>
/// Skill trồi từ mặt đất, nổ sau khi hoàn tất animation trồi.
/// Gây dame khi animation nổ bắt đầu.
/// </summary>
public class SummonSkill : RangedDamage
{
    [SerializeField] public string skillID;
    [SerializeField] public float cooldown = 0f;
    private Animator anim;
    private Collider2D damageCollider;
    private bool hasExploded = false;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        damageCollider = GetComponent<Collider2D>();
    }

    public void ActivateProjectile()   // hàm đã có – Player gọi hàm này
    {
        hasExploded = false;
        gameObject.SetActive(true);
        if (damageCollider) damageCollider.enabled = false;
    }

    /// <summary>
    /// Gọi từ animation event khi animation "Summon" kết thúc.
    /// </summary>
    public void OnSummonEnd()
    {
        if (anim)
            anim.SetTrigger("Explode"); // Chuyển sang animation nổ
    }

    /// <summary>
    /// Gọi từ animation event khi animation "Explode" bắt đầu.
    /// </summary>
    public void OnExplosionStart()
    {
        if (hasExploded) return;

        hasExploded = true;
        if (damageCollider) damageCollider.enabled = true;

        // Tạo mảng tạm thời để lưu các collider bị trúng
        Collider2D[] results = new Collider2D[10];
        ContactFilter2D filter = new ContactFilter2D().NoFilter();
        int hitCount = damageCollider.OverlapCollider(filter, results);

        for (int i = 0; i < hitCount; i++)
        {
            Collider2D col = results[i];
            if (col != null && col.CompareTag("Enemy"))
            {
                base.OnTriggerEnter2D(col); // Gây dame nếu là enemy
            }
        }

        // Tắt collider sau khi dame nếu bạn không muốn gây liên tục
        if (damageCollider) damageCollider.enabled = false;
    }

    /// <summary>
    /// Gọi từ animation event khi animation nổ kết thúc.
    /// </summary>
    public void OnExplosionEnd()
    {
        gameObject.SetActive(false);
    }
}
