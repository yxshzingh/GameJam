using UnityEngine;

public class DestroyOffScreen : MonoBehaviour
{
    public float yThreshold = -6.5f; // Adjust this value based on your game's ground level
    public int damage = 20; // Amount of damage to deal to the player

    void Update()
    {
        if (transform.position.y < yThreshold)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}