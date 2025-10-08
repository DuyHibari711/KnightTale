using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DropItem
{
    public GameObject itemPrefab;
    [Range(0f, 1f)] public float dropChance = 1.0f;
}

public class EnemyDrop : MonoBehaviour
{
    public List<DropItem> dropItems;

    public void Drop()
    {
        foreach (var drop in dropItems)
        {
            if (Random.value <= drop.dropChance)
            {
                // Random lệch nhẹ theo hướng bên cạnh enemy
                Vector2 offset = new Vector2(1f , -1f); 
                Vector2 spawnPos = (Vector2)transform.position + offset;

                GameObject item = Instantiate(drop.itemPrefab, spawnPos, Quaternion.identity);

                // Gắn hiệu ứng nếu có
                var bounce = item.GetComponent<BounceEffect>();
                if (bounce != null) bounce.StartBounce();
            }
        }
    }

}
