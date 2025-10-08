using UnityEngine;

public class RangedDamage : MonoBehaviour
{
    [SerializeField] protected float damage;

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Enemy")
            collision.GetComponent<HealthEnemy>().TakeDamageEnemy(damage);
    }
}
