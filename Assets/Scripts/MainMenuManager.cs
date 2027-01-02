using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("ForestMap");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
