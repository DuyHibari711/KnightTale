using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] public float startingHealth;
    [SerializeField] private GameoverController gameOver;
    [SerializeField] private GameObject healthBarUI;
    [SerializeField] public int def;

    public float currentHealth { get; private set; }
    private Animator anim;
    private bool dead;
    private AudioManager audioManager;

    private void Awake()
    {
        currentHealth = startingHealth;
        anim = GetComponent<Animator>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    private void Knockback()
    {
        float knockbackForce = 10f;
        Vector2 dir = (transform.position - GameObject.FindWithTag("Enemy").transform.position).normalized;
        transform.position += (Vector3)(dir * knockbackForce * Time.deltaTime);
    }
    //Chịu sát thương, mất máu và chết
    public void TakeDamage(float rawDamage)
    {
        float finalDamage = Mathf.Max(1f, rawDamage - def);

        currentHealth = Mathf.Clamp(currentHealth - finalDamage, 0, startingHealth);

        if (currentHealth > 0)
        {
            anim.SetTrigger("Hurt");
            audioManager.PlaySFXHit();
            Knockback();
        }
        else if (!dead)
        {
            anim.SetTrigger("Die");
            GetComponent<PlayerController>().enabled = false;
            dead = true;

            if (healthBarUI != null) healthBarUI.SetActive(false);
            gameOver.GameOver();
        }
    }

    public void SetDefense(int value)
    {
        def = value;
        Debug.Log($"DEF đặt lại = {def}");
    }

    public void AddHealth(int amount)
    {
        startingHealth += amount;
        currentHealth += amount;

        Debug.Log($"HP +{amount}  (Hiện tại: {currentHealth}/{startingHealth})");
    }
    public void SetHealth(float value)
    {
        currentHealth = Mathf.Clamp(value, 0, startingHealth);
    }
}