using Assets.Script;
using UnityEngine;

public class MiniGameManager : MonoBehaviour
{
    [Header("Chrono")]
    [SerializeField] private RectTransform timerBar;
    [SerializeField] private float maxTime = 10f;

    private float initialTimerWidth;
    private GameObject minigamePanel; // Panel du mini-jeu, à changer selon le mini-jeu
    private IMiniGame miniGame; // Référence au mini-jeu actuel, à changer selon le mini-jeu
    private float currentTime;
    public bool IsPlaying { get; private set; } = false;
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
        if (IsPlaying)
        {
            ShowMinigame();
            return;
        }

        CurrentSession = session;
        ChooseMiniGame();
        if (miniGame == null || minigamePanel == null) return;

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
        ShowMinigame();
    }

    private void Update()
    {
        if (IsPlaying == false || timerBar == null) return;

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

    public void ShowMinigame() => minigamePanel.SetActive(true);

    public void HideMinigame() => minigamePanel.SetActive(false);

    private void WinGame()
    {
        CurrentSession?.Complete();
        IsPlaying = false;
        minigamePanel.SetActive(false);
        CurrentSession?.Close();
    }

    private void LoseGame()
    {
        IsPlaying = false;
        if (timerBar != null)
        {
            timerBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 0);
        }
        minigamePanel.SetActive(false);
        CurrentSession?.Close();
    }
}