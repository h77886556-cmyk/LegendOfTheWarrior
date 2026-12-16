using UnityEngine;
using System.Collections;

public class EnemyWaveSpawner2D : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;
    public int enemiesPerWave = 3;
    public float delayBetweenSpawns = 1f;
    public float delayBetweenWaves = 5f;
    IEnumerator Start()
    {
        while (enemyPrefab && spawnPoints != null && spawnPoints.Length > 0)
        {
            for (int i = 0; i < enemiesPerWave; i++)
            {
                Transform p = spawnPoints[Random.Range(0, spawnPoints.Length)];
                Instantiate(enemyPrefab, p.position, p.rotation);
                yield return new WaitForSeconds(delayBetweenSpawns);
            }
            yield return new WaitForSeconds(delayBetweenWaves);
        }
    }
}