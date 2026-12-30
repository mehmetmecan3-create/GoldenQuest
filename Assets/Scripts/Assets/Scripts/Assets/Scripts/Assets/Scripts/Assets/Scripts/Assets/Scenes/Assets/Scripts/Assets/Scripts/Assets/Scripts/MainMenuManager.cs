
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public string gameScene = "ForestMap";

    public void StartGame()
    {
        SceneManager.LoadScene(gameScene);
    }

    public void OpenSettings()
    {
        Debug.Log("Settings opened");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
