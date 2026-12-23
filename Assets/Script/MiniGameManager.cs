using Assets.Script;
using UnityEngine;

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

    public static MiniGameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void ChooseMiniGame()
    {
        var dragAndDrop = FindAnyObjectByType<MiniGame_DragAndDrop>(FindObjectsInactive.Include);
        if (dragAndDrop == null)
        {
            Debug.LogError("Aucun mini-jeu trouvé dans la scène.");
            return;
        }

        miniGame = dragAndDrop;
        minigamePanel = dragAndDrop.gameObject;
    }

    public void OpenMinigame(MiniGameSession session)
    {
        CurrentSession = session;
        ChooseMiniGame();
        if (miniGame == null || minigamePanel == null) return;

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

    private void Update()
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
            return;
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

    public void ShowMinigame()
    {
        if (minigamePanel != null) minigamePanel.SetActive(true);
    }

    public void HideMinigame()
    {
        if (minigamePanel != null) minigamePanel.SetActive(false);
    }

    private void WinGame()
    {
        State = MiniGameStates.Won;
        HideMinigame();

        var session = CurrentSession;
        CurrentSession = null;
        session?.Complete();
    }

    private void LoseGame()
    {
        State = MiniGameStates.Lost;
        timerBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 0);
        HideMinigame();

        var session = CurrentSession;
        CurrentSession = null;
        session?.Close();
    }
}