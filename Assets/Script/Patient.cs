using System;
using TMPro;
using UnityEngine;
using static Assets.Script.PatientStates;

namespace Assets.Script
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Patient : MonoBehaviour
    {
        [Header("Paramètres")]
        [Range(0f, 10f)] [SerializeField] private float moveSpeed = 7f;
        [SerializeField] private float timeBeforeDeath = 10f;
        [SerializeField] private float distanceToBed = 1.5f;

        [Header("Prefab Pablo")]
        [SerializeField] private GameObject PabloPrefab;

        [Header("UI")]
        [SerializeField] private TMP_Text TimerText;
        [SerializeField] private TMP_Text Interaction;

        [field: SerializeField]
        public PatientStates State { get; private set; }

        public WaitingRoom WaitingRoom { get; set; }

        private Seat _seat;
        private Rigidbody2D _rigidbody2D;
        private float _timer = 0f;
        private bool _preselected = false;

        private Transform _followTarget;
        private float _followDistance;
        private Room _assignedRoom;

        private void Awake()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            if (TimerText == null || Interaction == null)
            {
                Debug.LogError("TMP_Text component not found in children.");
            }
            else
            {
                Interaction.SetText("");
            }
        }

        private void Update()
        {
            switch (State)
            {
                case Arriving:
                    HandleArriving();
                    break;

                case Waiting:
                    HandleWaiting();
                    break;

                case FollowingPlayer:
                    HandleFollowing();
                    break;

                case Laying:
                    HandleLaying();
                    break;

                case Dead:
                    Instantiate(PabloPrefab, transform.position, Quaternion.identity);
                    State = Exited;
                    break;

                case WalkingOut:
                    Movement.Move(Vector2.left, moveSpeed, _rigidbody2D);
                    if (_rigidbody2D.position.x < -11f)
                    {
                        State = Exited;
                    }
                    break;

                case Exited:
                    Destroy(gameObject);
                    break;

                case Running:
                default:
                    break;
            }
        }

        public void SetPreselected(bool isPreselected)
        {
            if (_preselected == isPreselected) return;

            _preselected = isPreselected;
            if (Interaction != null)
            {
                Interaction.SetText(_preselected ? "E" : "");
            }
        }

        public void StartFollowing(Transform target, float followDistance)
        {
            ReleaseSeat();
            SetPreselected(false);
            if (TimerText != null) TimerText.SetText("");

            _followTarget = target;
            _followDistance = followDistance;
            State = FollowingPlayer;
        }

        public void AssignToRoom(Room room)
        {
            _assignedRoom = room;
            _followTarget = null;
            State = Laying;
        }

        public void Heal()
        {
            _rigidbody2D.rotation = 0f;
            _assignedRoom = null;
            State = WalkingOut;
        }

        private void HandleArriving()
        {
            if (_seat == null)
            {
                _seat = WaitingRoom.GetFirstEmpty();
                if (_seat != null) _seat.IsOccupied = true;
                return;
            }

            Vector2 direction = _seat.SeatObject.transform.position - transform.position;
            if (direction.magnitude > 0.1f)
            {
                Movement.Move(direction.normalized, moveSpeed, _rigidbody2D);
            }
            else
            {
                Movement.Move(Vector2.zero, moveSpeed, _rigidbody2D);
                State = Waiting;
            }
        }

        private void HandleWaiting()
        {
            _timer += Time.deltaTime;
            float remaining = timeBeforeDeath - _timer;

            if (remaining <= 0f)
            {
                TimerText.SetText("0");
                ReleaseSeat();
                SetPreselected(false);
                State = Dead;
                return;
            }

            TimerText.SetText("{0:0}", remaining);
        }

        private void HandleFollowing()
        {
            if (_followTarget == null) return;

            Vector2 direction = Movement.CoordinatesToFollowPlayer(transform, _followTarget, _followDistance);
            Movement.Move(direction, moveSpeed, _rigidbody2D);
        }

        private void HandleLaying()
        {
            if (_assignedRoom == null) return;

            Vector2 toBed = (Vector2)_assignedRoom.BedPosition - _rigidbody2D.position;
            if (toBed.magnitude > distanceToBed)
            {
                Movement.Move(toBed.normalized, moveSpeed, _rigidbody2D);
            }
            else
            {
                _rigidbody2D.linearVelocity = Vector2.zero;
                transform.position = new Vector2(_assignedRoom.BedPosition.x, _assignedRoom.BedPosition.y);
                _rigidbody2D.rotation = -90f;
            }
        }

        private void ReleaseSeat()
        {
            if (_seat != null)
            {
                _seat.IsOccupied = false;
                _seat = null;
            }
        }
    }
}