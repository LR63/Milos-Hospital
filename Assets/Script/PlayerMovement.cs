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
        private Rigidbody2D _rigidbody2D;

        private void Start()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();

            _moveAction = InputSystem.actions.FindAction("Move");
            if (_moveAction == null)
            {
                throw new NullReferenceException("InputAction 'Move' introuvable.");
            }
        }

        private void Update()
        {
            Vector2 moveInput = canMove ? _moveAction.ReadValue<Vector2>() : Vector2.zero;
            Movement.Move(moveInput, moveSpeed, _rigidbody2D);
        }
    }
}