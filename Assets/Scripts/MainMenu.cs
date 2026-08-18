using UnityEngine;
using UnityEngine.SceneManagement;//gives access to scene management system

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("Breakout");//loads into another scene
    }
}