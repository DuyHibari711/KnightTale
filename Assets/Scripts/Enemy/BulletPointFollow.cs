using UnityEngine;

public class BulletPointFollow : MonoBehaviour
{
    private Transform enemy;

    [SerializeField] private float offsetX = 1f;   
    [SerializeField] private float offsetY = 0.5f; 

    private void Awake()
    {
        // Nếu chưa gán thủ công, tự động tìm enemy là cha có tag "RangedEnemy"
        if (transform.parent != null && transform.parent.CompareTag("RangedEnemy"))
        {
            enemy = transform.parent;
        }
    }

    private void LateUpdate()
    {
        if (enemy == null) return;

        // Xác định hướng enemy đang nhìn
        float direction = enemy.localScale.x > 0 ? 1f : -1f;

        // Đặt BulletPoint phía trước mặt enemy
        transform.position = enemy.position + new Vector3(direction * offsetX, offsetY, 0f);
    }
}
