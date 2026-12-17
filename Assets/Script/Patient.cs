using Script;
using System;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using static Script.PatientStates;
using Unity.VisualScripting;
using Assets.Script;

namespace Assets.Script
{
    public class Patient : MonoBehaviour
    {
        [Header("Paramètres")] [Range(0f, 10f)]
        public float moveSpeed = 7f;

        public PatientStates state;
        public float timeBeforeDeath = 10f;
        public float distanceToBed = 1.5f;

        public bool preselected = false;

        [Header("Prefab Pablo")] public GameObject PabloPrefab;

        public WaitingRoom WaitingRoom { get; set; }
        private Seat _seat;
        private Rigidbody2D _rigidbody2D;
        private float timer = 0f;
        public TMP_Text TimerText;
        public TMP_Text Interaction;

        public Vector2 SelfDirection { get; set; }
        public Room assignedRoom;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
            if (TimerText == null || Interaction == null)
            {
                Debug.LogError("TMP_Text component not found in children.");
            }

            SelfDirection = Vector2.zero;
        }

        private void MoveToSeat()
        {
            if (_seat != null)
            {
                Vector2 direction = _seat.SeatObject.transform.position - transform.position;
                float distance = direction.magnitude;
                if (distance > 0.1f)
                {
                    Vector2 moveDirection = direction.normalized;
                    Movement.Move(moveDirection, moveSpeed, _rigidbody2D);
                }
                else
                {
                    Movement.Move(Vector2.zero, moveSpeed, _rigidbody2D);
                    state = Waiting;
                }
            }
        }

        // Update is called once per frame
        private void Update()
        {
            Interaction.SetText(preselected ? "E" : "");
            switch (state)
            {
                case Arriving:
                    // Arriving at the hospital
                    if (_seat != null)
                    {
                        MoveToSeat();
                    }
                    else
                    {
                        _seat = WaitingRoom.GetFirstEmpty();
                        _seat.IsOccupied = true;
                    }
                    break;
                case Waiting:
                    // Waiting for an empty room
                    timer += Time.deltaTime;
                    if (timer > timeBeforeDeath)
                    {
                        _seat.IsOccupied = false;
                        state = Dead;
                    }

                    if (timeBeforeDeath - timer < 0) TimerText.SetText("0");
                    else TimerText.SetText("{0:0}", timeBeforeDeath - timer);
                    break;
                case FollowingPlayer:
                    TimerText.SetText("");
                    Movement.Move(SelfDirection, moveSpeed, _rigidbody2D);
                    break;
                case Laying:
                    var toBed = (Vector2)assignedRoom.bed.position - _rigidbody2D.position;
                    if (toBed.magnitude > distanceToBed)
                    {
                        SelfDirection = toBed.normalized;
                        Movement.Move(SelfDirection, moveSpeed, _rigidbody2D);
                    }
                    else
                    {
                        _rigidbody2D.linearVelocity = Vector2.zero;
                        transform.position = new Vector2(assignedRoom.bed.position.x, assignedRoom.bed.position.y);
                        _rigidbody2D.rotation = -90;
                    }
                    // Waiting for treatment
                    break;
                case Dead:
                    // Dead
                    _ = Instantiate(PabloPrefab, transform.position, Quaternion.identity);
                    state = Exited;
                    break;
                case Running:
                    // Panic
                    break;
                case WalkingOut:
                    // Leaving after treatment
                    Movement.Move(new Vector2(-1, 0), moveSpeed, _rigidbody2D);
                    if (_rigidbody2D.position.x < -11) state = Exited;
                    break;
                case Exited:
                    // Ready to be removed from the list
                    Destroy(this.gameObject);
                    break;
                default:
                    break;
            }
        }
        public void Heal()
        {
            _rigidbody2D.rotation = 0f;
            assignedRoom = null;
            state = WalkingOut;
        }
    }
}