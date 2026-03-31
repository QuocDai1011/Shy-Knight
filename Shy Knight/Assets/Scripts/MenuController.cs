using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [SerializeField] private GameObject StartGamePanel;
    [SerializeField] private GameObject TutorialPanel;
    [SerializeField] private PlayerData playerData;

    public void PlayGame()
    {
        playerData.ResetData();
        StartGamePanel.SetActive(false);
        SceneManager.LoadScene("GamePlay");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void ShowTutorialPanel()
    {
        StartGamePanel.SetActive(false);
        TutorialPanel.SetActive(true);
    }

    public void GoBack()
    {
        TutorialPanel.SetActive(false);
        StartGamePanel.SetActive(true);
    }

}
