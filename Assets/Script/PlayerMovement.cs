using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Script;
using UnityEngine.Serialization;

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

        private Rigidbody2D _rigidbody2D;
        public Boolean IsGuidingAPatient { get; set; }

        // private SpriteRenderer _spriteRenderer;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
            
            _moveAction = InputSystem.actions.FindAction("Move");
            if (_moveAction == null) throw new NullReferenceException("Couldn't find InputAction");
            
            _interaction = InputSystem.actions.FindAction("Interact");
            if (_interaction == null) throw new NullReferenceException("Couldn't find InputAction");
            
            //_spriteRenderer = gameObject.transform.Find("Sprites").GetComponent<SpriteRenderer>();
            IsGuidingAPatient = false;
        }

        // Update is called once per frame
        private void Update()
        {
            _move = _moveAction.ReadValue<Vector2>();
            isInteracting = (_interaction.ReadValue<float>()==1.0f);
            Movement.Move(_move, moveSpeed, _rigidbody2D);

            if (isInteracting)
            {
                Debug.Log("Interacting");
            }
            if (canMove)
            {
                Movement.Move(_move, moveSpeed, _rigidbody2D);
            } else 
            {
                Movement.Move(Vector2.zero, moveSpeed, _rigidbody2D);
            }
        }
    }
}