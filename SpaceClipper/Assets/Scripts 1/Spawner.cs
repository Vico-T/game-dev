using System.Runtime.CompilerServices;
using UnityEngine;

public class Spawner : MonoBehaviour
{
[SerializeField] private GameObject[] shipPrefabs;
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private float minY;
    [SerializeField] private float maxY;
    private float timer;
    [SerializeField] private int shipsPerWave = 3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer = timer - Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnWave();
            timer = spawnInterval;
        }
    }

    private void SpawnShip()
    {
        int index = Random.Range(0, shipPrefabs.Length);
        float y = Random.Range(minY, maxY);
        Vector3 position = new Vector3(transform.position.x, y, 0f);
        GameObject prefab = shipPrefabs[index];
        Instantiate(prefab, position, prefab.transform.rotation);
    }
    private void SpawnWave()
    {
        for (int i = 0; i < shipsPerWave; i++) {
            SpawnShip();
        }
    }
}
