using Assets.Script;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class EnterMiniGame : MonoBehaviour
{
    public MinigameManager manager;
    public Room Room { get; set; }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && manager != null)
        {
            if (manager.IsPlaying && manager.EnterMiniGame == this)
            {
                manager.ShowMinigame();
            }
            else if (!manager.IsPlaying)
            {
                if (GetComponent<SpriteRenderer>() == null)
                {
                    Debug.LogError("SpriteRenderer component not found in EnterMiniGame.");
                }
                else
                {
                    GetComponent<SpriteRenderer>().enabled = true;
                }
                manager.OpenMinigame(this);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && manager != null)
        {
            manager.HideMinigame();
        }
    }
}