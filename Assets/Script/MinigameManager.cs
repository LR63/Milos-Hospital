using Assets.Script;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Singleton
public class MiniGameManager : MonoBehaviour
{
    [Header("Chrono")]
    public RectTransform timerBar;
    public float maxTime = 10f;
    private float initialTimerWidth;

    private GameObject minigamePanel; // Panel du mini-jeu, à changer selon le mini-jeu
    private IMiniGame miniGame; // Référence au mini-jeu actuel

    private float currentTime;
    public bool IsPlaying { get; private set; } = false;

    private static readonly MiniGameManager instance = new();

    private MiniGameManager(){}

    public static MiniGameManager Instance
    {
        get { return instance; }
    }

    private void ChooseMiniGame()
    {
        // Choisit le mini-jeu à jouer (ici, on choisit juste MiniGame_DragAndDrop en attendant d'autres options)
        minigamePanel = FindAnyObjectByType<MiniGame_DragAndDrop>().gameObject;
        miniGame = FindAnyObjectByType<MiniGame_DragAndDrop>();
        if (miniGame == null || minigamePanel == null)
        {
            Debug.LogError("Aucun mini-jeu trouvé dans la scène.");
            return;
        }
    }

    public void OpenMinigame()
    {
        ChooseMiniGame();
        currentTime = maxTime;
        IsPlaying = true;
        if (timerBar != null)
        {
            if (initialTimerWidth == 0)
            {
                initialTimerWidth = timerBar.rect.width;
            }
            timerBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, initialTimerWidth);
        }
        miniGame.InitMiniGame();
        minigamePanel.SetActive(true);
    }

    void Update()
    {
        if (!IsPlaying || timerBar == null) return;

        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            float percent = currentTime / maxTime;
            timerBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, initialTimerWidth * percent);
        }
        else
        {
            LoseGame();
        }

        if (miniGame.IsMiniGameWon())
        {
            WinGame();
        }
        else if (miniGame.IsMiniGameLost())
        {
            LoseGame();
        }
    }

    public void ShowMinigame() => minigamePanel.SetActive(true);

    public void HideMinigame() => minigamePanel.SetActive(false);

    private void WinGame()
    {
        CloseMinigame();
    }

    private void LoseGame()
    {
        timerBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 0);
        CloseMinigame();
    }

    private void CloseMinigame()
    {
        IsPlaying = false;
        minigamePanel.SetActive(false);
    }
}