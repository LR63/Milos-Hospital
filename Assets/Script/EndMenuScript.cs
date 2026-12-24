using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndMenuScript : MonoBehaviour
{
    [SerializeField] private TMP_Text ChronoText;
    [SerializeField] private float TimeBeforeQuit = 20f;
    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;
        if (TimeBeforeQuit - timer < 0) ChronoText.SetText("0");
        else ChronoText.SetText("{0:0}", TimeBeforeQuit - timer);

        if (timer > TimeBeforeQuit)
        {
            SceneManager.LoadScene("Menu");
        }
    }
    public void RestartGame()
    {
        SceneManager.LoadScene("Hospital");
    }

    public void GetBackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}