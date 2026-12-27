using System;
using TMPro;
using UnityEngine;
using static Assets.Script.PatientStates;

namespace Assets.Script
{
    [RequireComponent(typeof(PatientMovement))]
    public class Patient : MonoBehaviour
    {
        [Header("Paramètres")]
        [SerializeField] private float timeBeforeDeath = 10f;

        [Header("Prefab Pablo")]
        [SerializeField] private GameObject PabloPrefab;

        [Header("UI")]
        [SerializeField] private TMP_Text TimerText;
        [SerializeField] private TMP_Text Interaction;

        [field: SerializeField]
        public PatientStates State { get; private set; }

        public WaitingRoom WaitingRoom { get; set; }

        private Seat _seat;
        private float _timer = 0f;
        private bool _preselected = false;
        private PatientMovement _movement;
        private Transform _followTarget;
        private float _followDistance;
        private Room _assignedRoom;

        private void Awake()
        {
            _movement = GetComponent<PatientMovement>();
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
                    if (_movement.WalkOut())
                    {
                        State = Exited;
                    }
                    break;

                case Exited:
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
            _movement.ResetRotation();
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
            if (_movement.MoveTowards(_seat.SeatObject.transform.position))
            {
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
            _movement.Follow(_followTarget, _followDistance);
        }

        private void HandleLaying()
        {
            if (_assignedRoom == null) return;
            _movement.MoveToBed(_assignedRoom.BedPosition);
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