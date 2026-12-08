using UnityEngine;
using UnityEngine.SceneManagement;

public class EndMenuScript : MonoBehaviour
{
    public void RestartGame()
    {
        SceneManager.LoadScene("Hospital");
    }

    public void GetBackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}