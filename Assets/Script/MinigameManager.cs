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
    private IMiniGame miniGame; // Référence au mini-jeu actuel, à changer selon le mini-jeu
    private float currentTime;
    public MiniGameStates State { get; set; } = MiniGameStates.Waiting;
    public MiniGameSession CurrentSession { get; private set; }

    // Implémentation et initialisation du singleton
    private static readonly MiniGameManager instance = new();
    private MiniGameManager() { }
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

    public void OpenMinigame(MiniGameSession session)
    {
        CurrentSession = session;
        ChooseMiniGame();
        currentTime = maxTime;
        State = MiniGameStates.Playing;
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
        if (State != MiniGameStates.Playing || timerBar == null) return;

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
        State = MiniGameStates.Won;
        minigamePanel.SetActive(false);
        var session = CurrentSession;
        CurrentSession = null;
        session?.Complete();
    }

    private void LoseGame()
    {
        State = MiniGameStates.Lost;
        timerBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 0);
        minigamePanel.SetActive(false);
        var session = CurrentSession;
        CurrentSession = null;
        session?.Close();
    }

}