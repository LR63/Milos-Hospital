using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Singleton
public class MinigameManager : MonoBehaviour
{
    [Header("Chrono")]
    public RectTransform timerBar;
    public float maxTime = 10f;
    private float initialTimerWidth;

    [Header("Événements personnalisés")]
    public UnityEvent onGameStart; // Fonction init du mini-jeu, à changer selon le mini-jeu

    [Header("Panel du mini-jeu")]
    public GameObject minigamePanel; // Panel du mini-jeu, à changer selon le mini-jeu

    private float currentTime;
    public bool IsPlaying { get; private set; } = false;

    private static readonly MinigameManager instance = new();

    private MinigameManager(){}

    public static MinigameManager Instance
    {
        get { return instance; }
    }

    public void OpenMinigame()
    {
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

        onGameStart.Invoke();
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
    }

    public void ShowMinigame() => minigamePanel.SetActive(true);

    public void HideMinigame() => minigamePanel.SetActive(false);

    public void WinGame()
    {
        CloseMinigame();
    }

    public void LoseGame()
    {
        timerBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 0);
        CloseMinigame();
    }

    public void CloseMinigame()
    {
        IsPlaying = false;
        minigamePanel.SetActive(false);
    }
}