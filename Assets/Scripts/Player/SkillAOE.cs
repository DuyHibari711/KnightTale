using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillAOE : RangedDamage
{
    [Header("Thiết lập AOE")]
    [SerializeField] public string skillID;
    [SerializeField] private float damageInterval = 1f; // Bao lâu gây dame lại 1 lần với cùng enemy
    [SerializeField] public float cooldown = 0f;

    private Dictionary<int, float> enemyLastHitTime = new Dictionary<int, float>();
    private Animator anim;

    private void OnEnable()
    {
        if (anim == null)
            anim = GetComponent<Animator>();

        enemyLastHitTime.Clear(); // Reset lại khi kích hoạt skill

        // Chờ animation kết thúc rồi tắt object
        StartCoroutine(WaitUntilAnimationEnd());
    }

    private IEnumerator WaitUntilAnimationEnd()
    {
        // Đợi 1 frame để Animator đảm bảo đã vào đúng state
        yield return null;

        float animLength = anim.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(animLength);

        Deactivate();
    }

    private void OnTriggerStay2D(Collider2D col)
    {
        if (!col.CompareTag("Enemy")) return;

        int id = col.GetInstanceID();
        float timeNow = Time.time;

        if (!enemyLastHitTime.ContainsKey(id) || timeNow - enemyLastHitTime[id] >= damageInterval)
        {
            enemyLastHitTime[id] = timeNow;
            DealDamage(col);
        }
    }

    protected virtual void DealDamage(Collider2D col)
    {
        // Gọi hàm gây sát thương từ class cha
        base.OnTriggerEnter2D(col); // Hoặc gọi logic tùy chỉnh tại đây
    }

    private void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
