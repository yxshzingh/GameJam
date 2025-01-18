using UnityEngine;
using UnityEngine.UI;
using TMPro; // Add this line

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public Slider healthBar; // Assign the health bar UI element in the Inspector
    public TextMeshProUGUI deathMessageText; // Assign the death message UI element in the Inspector
    public static float player1SurvivedTime;
    public static float player2SurvivedTime;
    private float startTime;

    void Start()
    {
        currentHealth = maxHealth;
        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
        startTime = Time.time;
    }

    void Update()
    {
        if (gameObject.name == "Player1")
        {
            player1SurvivedTime = Time.time - startTime;
        }
        else if (gameObject.name == "Player2")
        {
            player2SurvivedTime = Time.time - startTime;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        healthBar.value = currentHealth;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // Handle player death (e.g., respawn, game over)
        Debug.Log(gameObject.name + " has died!");
        if (gameObject.name == "Player1")
        {
            deathMessageText.text = "Player1 has died!";
        }
        else if (gameObject.name == "Player2")
        {
            deathMessageText.text = "Player2 has died!";
        }

        GameManager.Instance.PlayerDied(); // Call PlayerDied instead of CheckWinner

        Destroy(gameObject); // Destroy the player GameObject
    }
}