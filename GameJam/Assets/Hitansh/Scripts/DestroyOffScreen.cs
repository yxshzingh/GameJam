using UnityEngine;

public class DestroyOffScreen : MonoBehaviour
{
    public float yThreshold = -1f; // Adjust this value based on your game's ground level
    public int damage = 20; // Amount of damage to deal to the player

    void Update()
    {
        if (transform.position.y < yThreshold)
        {
            Debug.Log("Meteor destroyed off-screen");
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Collision detected with: " + collision.gameObject.name);
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player hit: " + collision.gameObject.name);
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                Debug.Log("PlayerHealth component found on: " + collision.gameObject.name);
                playerHealth.TakeDamage(damage);
            }
            Debug.Log("Destroying meteor after collision with player");
            Destroy(gameObject); // Destroy the meteor after it hits the player
        }
        else if (collision.gameObject.CompareTag("Ground"))
        {
            Debug.Log("Meteor hit the ground: " + collision.gameObject.name);
            Destroy(gameObject); // Destroy the meteor after it hits the ground
        }
        else
        {
            Debug.Log("Collision with non-player object: " + collision.gameObject.name);
        }
    }
}