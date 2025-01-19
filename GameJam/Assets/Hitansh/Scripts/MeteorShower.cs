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
        GameObject meteor = Instantiate(meteorPrefab, spawnPosition, Quaternion.identity);

        // Debug log to check if the meteor is instantiated correctly
        Debug.Log("Meteor instantiated at position: " + spawnPosition);

        // Ensure the meteor has a Sprite Renderer component
        SpriteRenderer spriteRenderer = meteor.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            // Force assign the sprite from the prefab
            spriteRenderer.sprite = meteorPrefab.GetComponent<SpriteRenderer>().sprite;
            Debug.Log("Meteor sprite assigned: " + spriteRenderer.sprite.name);
        }
        else
        {
            Debug.LogError("Meteor does not have a Sprite Renderer component!");
        }
    }
}