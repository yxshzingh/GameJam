using UnityEngine;

public class DestroyOffScreen : MonoBehaviour
{
    public float yThreshold = -6.5f; // Adjust this value based on your game's ground level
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
        Debug.Log("Collision detected with: " + collision.gameObject.name); // Add this line
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player hit: " + collision.gameObject.name); // Add this line
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                Debug.Log("PlayerHealth component found on: " + collision.gameObject.name); // Add this line
                playerHealth.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("Collision with non-player object: " + collision.gameObject.name); // Add this line
        }
    }
}