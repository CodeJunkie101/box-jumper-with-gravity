using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnrate = 0.5f;

    public float leftEdgeX = -9f;
    public float rightEdgeX = 9f;
    public float minY = -4.25f;
    public float maxY = 4.85f;

    void Start()
{
    

    InvokeRepeating("SpawnEnemy", 1f, spawnrate);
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
