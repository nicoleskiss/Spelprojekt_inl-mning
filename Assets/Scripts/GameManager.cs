using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI")]
    public GameObject lostScreen;

    void Awake()
    {
        instance = this;
        if (lostScreen != null)
            lostScreen.SetActive(false);
    }

    public void PlayerLost()
    {
        // Freeze the game
        Time.timeScale = 0f;

        // Show the lost screen
        if (lostScreen != null)
            lostScreen.SetActive(true);
    }

    public void ReturnToMenu()
    {
        // Unfreeze time before changing scene
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}