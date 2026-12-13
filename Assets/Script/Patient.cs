using Script;
using System;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using static Script.PatientStates;

namespace Assets.Script
{
    public class Patient : MonoBehaviour
    {
        [Header("Paramètres")]
        [Range(0f, 10f)] public float moveSpeed = 7f;
        public PatientStates state = WalkingOut;
        public float timeBeforeDeath = 10f;

        [Header("Prefab Pablo")]
        public GameObject PabloPrefab;

        public WaitingRoom WaitingRoom { get; set; }
        private Seat _seat;
        private Rigidbody2D _rigidbody2D;
        private float timer = 0f;
        private TMP_Text _textMeshPro;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
            _textMeshPro = GetComponentInChildren<TMP_Text>();
            if (_textMeshPro == null)
            {
                Debug.LogError("TMP_Text component not found in children.");
            }
            // Debug.Log(state);
        }

        private void MoveToSeat()
        {
            if (_seat != null)
            {
                Vector2 direction = _seat.SeatObject.transform.position - transform.position;
                float distance = direction.magnitude;
                if (distance > 0.2f)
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
                    if (timeBeforeDeath - timer < 0) _textMeshPro.SetText("0");
                    else _textMeshPro.SetText("{0:0}", timeBeforeDeath - timer);
                    break;
                case Walking:
                    // Walking toward a room
                    break;
                case Laying:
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
                    Debug.Log("c'est pas normal");
                    break;
            }
        }
    }
}