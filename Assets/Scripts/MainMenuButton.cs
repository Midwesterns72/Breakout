using UnityEngine;
using UnityEngine.SceneManagement;//gives access to scene management system

public class MainMenuButton : MonoBehaviour
{
    public void ReturnMainMenu()
    {
        SceneManager.LoadScene("MainMenu");//loads into another scene
    }
}