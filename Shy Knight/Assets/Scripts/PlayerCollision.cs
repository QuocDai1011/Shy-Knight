using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private GameManager gameManager;
    private AudioManager audioManager;

    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (gameManager.IsGameOver() || gameManager.IsGameWon()) return;

        if (other.CompareTag("Coin"))
        {
            gameManager.InscreaScore(1);
            audioManager.PlayCoinClip();
            Destroy(other.gameObject);
        }

        if(other.CompareTag("Trap"))
        {
            gameManager.GameOver();
        }

        if (other.CompareTag("DeathZone"))
        {
            gameManager.GameOver();
        }

        if (other.CompareTag("Enemy"))
        {
            gameManager.GameOver();
            Debug.Log("Cham enemy");
        }

        if(other.CompareTag("Key"))
        {
            gameManager.InscreaScore(5);
            Destroy(other.gameObject);
            gameManager.NextLevel();
        }
    }
}
