using Assets.Script;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PabloScript : MonoBehaviour
{
    [Header("Paramètres")]
    [Range(0f, 10f)][SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float distanceNearPlayer = 1.5f; // Distance à laquelle Pablo considère qu'il est "proche" du joueur
    [SerializeField] private float timeBeforeDisappear = 5f;

    private float _timer = 0f;
    private Rigidbody2D _rigidbody2D;
    private Transform _playerTransform;
    private Game _game;
    private Vector2 _moveDirection;

    private void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _game = FindAnyObjectByType<Game>();

        var player = FindAnyObjectByType<PlayerMovement>();
        if (player != null)
        {
            _playerTransform = player.transform;
        }
    }

    private void Update()
    {
        TimerUpdate();
        if (_playerTransform == null) return;

        _moveDirection = Movement.CoordinatesToFollowPlayer(transform, _playerTransform, distanceNearPlayer);
        if (_moveDirection == Vector2.zero)
        {
            _game.EndGame();
        }
        Movement.Move(_moveDirection, moveSpeed, _rigidbody2D);
    }

    private void TimerUpdate()
    {
        _timer += Time.deltaTime;
        if (_timer > timeBeforeDisappear)
        {
            Destroy(this.gameObject);
        }
    }
}