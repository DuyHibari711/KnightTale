using UnityEngine;
using System.Collections;

public class EnemyRespawner : MonoBehaviour
{
    public static EnemyRespawner Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void RespawnEnemy(GameObject enemy, float delay)
    {
        StartCoroutine(RespawnAfterDelay(enemy, delay));
    }

    private IEnumerator RespawnAfterDelay(GameObject enemy, float delay)
    {
        yield return new WaitForSeconds(delay);
        enemy.SetActive(true);
        enemy.GetComponent<HealthEnemy>().Revive();
    }
}
