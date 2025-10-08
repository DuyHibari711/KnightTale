using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthEnemy : MonoBehaviour
{
    [SerializeField] private string enemyID;
    [SerializeField] public float startingHealth;
    [SerializeField] private int expReward; 
    [SerializeField] private Behaviour[] components;
    [SerializeField] private bool isBoss = false;
    [SerializeField] private FinishPoint finishPoint;


    public float currentHealth { get; private set; }
    private Animator anim;
    private bool dead;
    private SpriteRenderer spriteRenderer;
    private Vector3 initialPosition;
    

    private void Awake()
    {
        currentHealth = startingHealth;
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        initialPosition = transform.position;
    }

    public void TakeDamageEnemy(float _damage)
    {
        currentHealth = Mathf.Clamp(currentHealth - _damage, 0, startingHealth);

        if (currentHealth > 0)
        {
            anim.SetTrigger("Hurt");
            StartCoroutine(Knockback());
        }
        else
        {
            if (!dead)
            {
                anim.SetTrigger("Die");
                foreach (Behaviour component in components)
                {
                    component.enabled = false;
                }

                dead = true;

                // Drop
                EnemyDrop drop = GetComponent<EnemyDrop>();
                if (drop != null)
                    drop.Drop();

                Exp.instance.AddExp(expReward);


                // 👉 Phân biệt Boss và Enemy thường
                if (isBoss)
                {
                    if (finishPoint != null)
                        finishPoint.ShowFinishPoint();
                    StartCoroutine(BlinkThenDisappear());
                }
                else
                {
                    StartCoroutine(BlinkThenDisableAndRevive()); 
                }
            }


        }
    }


    private IEnumerator Knockback()
    {
        float knockbackTime = 1f;
        float knockbackForce = 10f;

        Vector2 dir = (transform.position - GameObject.FindWithTag("Player").transform.position).normalized;
        transform.position += (Vector3)(dir * knockbackForce * Time.deltaTime);

        yield return new WaitForSeconds(knockbackTime);
    }


    private IEnumerator BlinkThenDisableAndRevive()
    {
        float blinkDuration = 2f;
        float blinkInterval = 0.3f;
        float time = 0f;

        while (time < blinkDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(blinkInterval);
            time += blinkInterval;
        }

        spriteRenderer.enabled = true;
        gameObject.SetActive(false); // Tắt object

        // Gửi yêu cầu hồi sinh lên Respawner
        EnemyRespawner.Instance.RespawnEnemy(gameObject, 3f); // Hồi sinh sau 10 giây
    }

    private IEnumerator BlinkThenDisappear()
    {
        float blinkDuration = 2f;
        float blinkInterval = 0.5f;
        float time = 0f;

        while (time < blinkDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(blinkInterval);
            time += blinkInterval;
        }

        spriteRenderer.enabled = true;
        gameObject.SetActive(false);
    }


    public void StartBlink()
    {
        StartCoroutine(BlinkThenDisableAndRevive());
    }

    public void Heal(float amount)
    {
        if (dead) return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, startingHealth);
        anim.SetTrigger("Heal");
    }

    public void Revive()
    {
        transform.position = initialPosition; // ✅ Đặt lại vị trí gốc

        currentHealth = startingHealth;
        anim.SetTrigger("Idle"); // Hoặc trạng thái đứng chờ
        spriteRenderer.enabled = true;
        foreach (Behaviour component in components)
        {
            component.enabled = true;
        }
        dead = false;
        gameObject.SetActive(true); // Hiện lại enemy
    }
}