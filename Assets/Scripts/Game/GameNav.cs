using UnityEngine;
using UnityEngine.SceneManagement;

public class GameNav : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene("Gameplay");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Quit()
    {
        Application.Quit();
        // Debug.Log("Quit");
    }
    
}
