using UnityEngine;

public class MeteorShower : MonoBehaviour
{
    public GameObject meteorPrefab; // Assign the meteor prefab in the Inspector
    public float spawnInterval = 1f; // Time interval between spawns
    public float spawnRangeX = 10f; // Range of X positions for spawning

    private float timer;

    void Start()
    {
        timer = spawnInterval;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            SpawnMeteor();
            timer = spawnInterval;
        }
    }

    void SpawnMeteor()
    {
        float spawnPosX = Random.Range(-spawnRangeX, spawnRangeX);
        Vector2 spawnPosition = new Vector2(spawnPosX, transform.position.y);
        Instantiate(meteorPrefab, spawnPosition, Quaternion.identity);
    }
}