using UnityEngine;

public class KeySpawner : MonoBehaviour
{
    public GameObject keyPrefab;
    public int totalKeys = 3;
    public Vector2 spawnAreaMin = new Vector2(-10, -10);
    public Vector2 spawnAreaMax = new Vector2(10, 10);
    public LayerMask obstacleLayer;

    void Start()
    {
        SpawnKeys();
    }

    void SpawnKeys()
    {
        int spawned = 0;

        while (spawned < totalKeys)
        {
            Vector3 randomPos = new Vector3(
                Random.Range(spawnAreaMin.x, spawnAreaMax.x),
                0.5f,
                Random.Range(spawnAreaMin.y, spawnAreaMax.y)
            );
            if (!Physics.CheckSphere(randomPos, 0.5f, obstacleLayer))
            {
                Instantiate(keyPrefab, randomPos, Quaternion.identity);
                spawned++;
            }
        }
    }
}
