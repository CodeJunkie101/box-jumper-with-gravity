using UnityEngine;

public class EnemySpawner2 : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnRate = 1.5f;

    public float leftEdgeX = -9f;
    public float rightEdgeX = 9f;
    public float minY = -4.25f;
    public float maxY = 4.85f;

    void Start()
    {
        InvokeRepeating("SpawnEnemy", 1f, spawnRate);
    }

    void SpawnEnemy()
    {
        float y = Random.Range(minY, maxY);
        bool spawnLeft = Random.value > 0.5f;

        float x = spawnLeft ? leftEdgeX : rightEdgeX;
        Vector2 pos = new Vector2(x, y);

        Instantiate(enemyPrefab, pos, Quaternion.identity);
    }
}
