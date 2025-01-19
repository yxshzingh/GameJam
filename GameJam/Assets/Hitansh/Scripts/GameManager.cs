using UnityEngine;
using TMPro;
using System; // Add this line

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public TextMeshProUGUI winnerText; // Assign the winner text UI element in the Inspector
    public TextMeshProUGUI Player1Time; // Assign the player 1 time UI element in the Inspector
    public TextMeshProUGUI Player2Time; // Assign the player 2 time UI element in the Inspector
    private int playersDead = 0; // Add this line
    [SerializeField] GameObject gameOverUI;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        gameOverUI.SetActive(false);
    }

    public void PlayerDied()
    {
        playersDead++; // Increment the playersDead counter
        if (playersDead >= 2) // Check if both players have died
        {
            CheckWinner();
            gameOverUI.SetActive(true);
        }
    }

    public void CheckWinner()
    {
        if (PlayerHealth.player1SurvivedTime > PlayerHealth.player2SurvivedTime)
        {
            winnerText.text = "Player1 Wins!";
            Player1Time.text=PlayerHealth.player1SurvivedTime.ToString()+" s";
            Player2Time.text=PlayerHealth.player2SurvivedTime.ToString()+" s";
        }
        else if (PlayerHealth.player2SurvivedTime > PlayerHealth.player1SurvivedTime)
        {
            winnerText.text = "Player2 Wins!";
            Player2Time.text=PlayerHealth.player2SurvivedTime.ToString()+" s";
            Player1Time.text=PlayerHealth.player1SurvivedTime.ToString()+" s";
        }
        else
        {
            winnerText.text = "It's a Tie!";
        }
    }
}