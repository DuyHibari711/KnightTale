using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    public static ObjectPooler Instance;

    [System.Serializable]
    public class Pool
    {
        public string skillID;        // ID skill (ví dụ: "fireball", "iceshard")
        public GameObject prefab;     // Prefab của skill này
        public int poolSize = 7;      // Số lượng pool cho skill này
    }

    public List<Pool> pools;

    // Mỗi pool có hàng đợi GameObject
    private Dictionary<string, Queue<GameObject>> poolDictionary = new Dictionary<string, Queue<GameObject>>();
    // Lưu prefab để tạo mới khi pool hết
    private Dictionary<string, GameObject> prefabDictionary = new Dictionary<string, GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        foreach (Pool pool in pools)
        {
            Queue<GameObject> objectPool = new Queue<GameObject>();

            for (int i = 0; i < pool.poolSize; i++)
            {
                GameObject obj = Instantiate(pool.prefab);
                obj.SetActive(false);
                objectPool.Enqueue(obj);
            }

            poolDictionary[pool.skillID] = objectPool;
            prefabDictionary[pool.skillID] = pool.prefab;
        }
    }

    public GameObject GetSkill(string skillID, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(skillID))
        {
            Debug.LogWarning($"[ObjectPooler] Không tìm thấy pool skillID: {skillID}");
            return null;
        }

        Queue<GameObject> objectPool = poolDictionary[skillID];

        GameObject obj;

        if (objectPool.Count > 0)
        {
            obj = objectPool.Dequeue();
        }
        else
        {
            // Nếu pool hết, instantiate thêm mới
            GameObject prefab = prefabDictionary[skillID];
            obj = Instantiate(prefab);
        }

        obj.transform.position = position;
        obj.transform.rotation = rotation;
        obj.SetActive(true);

        return obj;
    }

    public void ReturnSkill(string skillID, GameObject obj)
    {
        if (!poolDictionary.ContainsKey(skillID))
        {
            Debug.LogWarning($"[ObjectPooler] Không tìm thấy pool skillID: {skillID} để trả về pool, destroy luôn object");
            Destroy(obj);
            return;
        }

        obj.SetActive(false);
        poolDictionary[skillID].Enqueue(obj);
    }

}
