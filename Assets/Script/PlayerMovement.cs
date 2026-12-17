using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using Assets.Script;
using TMPro;

namespace Assets.Script
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [Range(0f, 10f)] public float moveSpeed = 7f;
        public bool canMove = true;

        private InputAction _moveAction;
        private InputAction _interaction;

        private Vector2 _move;
        public bool isInteracting = false;
        public bool canDropPatient = false;

        public Room currentRoom;
        private readonly HashSet<Room> _roomsInRange = new();

        private Rigidbody2D _rigidbody2D;
        public Boolean IsGuidingAPatient { get; set; }

        public TMP_Text Interaction;

        // private SpriteRenderer _spriteRenderer;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
            _rigidbody2D.sleepMode = RigidbodySleepMode2D.NeverSleep;

            _moveAction = InputSystem.actions.FindAction("Move");
            if (_moveAction == null) throw new NullReferenceException("Couldn't find InputAction");

            _interaction = InputSystem.actions.FindAction("Interact");
            if (_interaction == null) throw new NullReferenceException("Couldn't find InputAction");

            //_spriteRenderer = gameObject.transform.Find("Sprites").GetComponent<SpriteRenderer>();
            IsGuidingAPatient = false;

            if (Interaction == null)
            {
                Debug.LogError("TMP_Text component not found in children.");
            }
        }

        // Update is called once per frame
        private void Update()
        {
            canDropPatient = IsGuidingAPatient && currentRoom != null && !currentRoom.isOccupied;

            if (Interaction != null)
            {
                Interaction.SetText(canDropPatient ? "E" : "");
            }

            _move = _moveAction.ReadValue<Vector2>();
            isInteracting = _interaction.WasPressedThisFrame();

            if (canMove)
            {
                Movement.Move(_move, moveSpeed, _rigidbody2D);
            }
            else
            {
                Movement.Move(Vector2.zero, moveSpeed, _rigidbody2D);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Room"))
            {
                var room = other.GetComponent<Room>();
                if (room == null)
                {
                    throw new NullReferenceException("Room couldn't be found");
                }

                _roomsInRange.Add(room);
                currentRoom = room;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Room"))
            {
                var room = other.GetComponent<Room>();
                if (room != null)
                {
                    _roomsInRange.Remove(room);
                    if (room == currentRoom)
                    {
                        currentRoom = _roomsInRange.FirstOrDefault();
                    }
                }
            }
        }
    }
}