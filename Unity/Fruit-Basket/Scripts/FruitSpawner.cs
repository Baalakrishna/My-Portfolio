using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    public GameObject fruitPrefab;
    public Transform[] spawnPoints;

    void Start()
    {
        InvokeRepeating(nameof(SpawnFruit), 1f, 1f);
    }

    void SpawnFruit()
    {
        int index = Random.Range(0, spawnPoints.Length);
        Instantiate(fruitPrefab, spawnPoints[index].position, Quaternion.identity);
    }
}
