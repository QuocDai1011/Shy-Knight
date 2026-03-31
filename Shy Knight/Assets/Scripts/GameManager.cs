using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //private int score = 0;
    [SerializeField] private PlayerData playerData;

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI levelText;

    //Game Over Panel
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI scoreTextGameOverPanel;
    private bool isGameOver = false;

    //Game Won Panel
    [SerializeField] private GameObject gameWonPanel;
    [SerializeField] private TextMeshProUGUI scoreTextGameWonPanel;
    private bool isGameWon = false;

    // Game pause panel
    [SerializeField] private GameObject gamePausedPanel;

    // Start is called before the first frame update
    void Start()
    {
        UpdateScoreText();
        UpdateLevelText();
        gameOverPanel.SetActive(false);
        gameWonPanel.SetActive(false);
        gamePausedPanel.SetActive(false); 
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOver || isGameWon) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Time.timeScale == 0f)
            {
                Resume();
            }
            else
            {
                Time.timeScale = 0f;
                gamePausedPanel.SetActive(true);
            }
        }
    }

    public void InscreaScore (int points)
    {
        playerData.IncreaseScore(points);
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        string text = playerData.Score.ToString();

        if(text.Length == 1) text = "00" + text;
        else if (text.Length == 2) text = "0" + text;

        scoreText.text = text;
    }

    private void UpdateLevelText()
    {
        levelText.text = "Level " + playerData.Level.ToString();
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        Time.timeScale = 0;
        gameOverPanel.SetActive(true);

        // Setting value of your score-text in game over panel 
        
        string text = playerData.Score.ToString();
        if (text.Length == 1) text = "00" + text;
        else if (text.Length == 2) text = "0" + text;
        scoreTextGameOverPanel.text = text;
    }

    public void GameWon()
    {
        isGameWon = true;
        Time.timeScale = 0;
        gameWonPanel.SetActive(true);

        string text = playerData.Score.ToString();
        if (text.Length == 1) text = "00" + text;
        else if (text.Length == 2) text = "0" + text;
        scoreTextGameWonPanel.text = text;
    }

    public bool IsGameOver() { return isGameOver; }
    public bool IsGameWon() { return isGameWon; }

    public void RestartGame()
    {
        isGameOver = false;
        isGameWon = false;
        playerData.ResetData();
        playerData.SetLevel(1);
        UpdateScoreText();
        Time.timeScale = 1f;
        SceneManager.LoadScene("GamePlay");
    }

    public void QuitGame()
    {
        Debug.Log("Da nhan Quit Game");
        Application.Quit();
    }

    public void GotoMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
        Time.timeScale = 1f;
    }

    public void Resume()
    {
        gamePausedPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void NextLevel()
    {
        playerData.IncreaseLevel();
        UpdateLevelText();
        if (playerData.Level > 2)
        {
            GameWon();
        }
        else
        {
            SceneManager.LoadScene("GamePlay2");
            Time.timeScale = 1f;
        }
    }
}
