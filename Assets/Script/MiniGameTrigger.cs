using Assets.Script;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class MiniGameTrigger : MonoBehaviour
{
    public MiniGameSession Session {get; set; }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) Session?.OnPlayerEnteredZone();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) Session?.OnPlayerExitedZone();
    }
}