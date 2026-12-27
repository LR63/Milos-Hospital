using System;
using TMPro;
using UnityEngine;
using static Assets.Script.PatientStates;

namespace Assets.Script
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PatientMovement : MonoBehaviour
    {
        [Header("Paramètres")]
        [Range(0f, 10f)][SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float distanceToTarget = 0.1f;
        private Rigidbody2D _rigidbody2D;

        private void Awake()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
        }

        public bool MoveTowards(Vector2 targetPosition) // Renvoie true si arrivé à destination
        {
            Vector2 direction = targetPosition - (Vector2)transform.position;
            if (direction.magnitude > distanceToTarget)
            {
                Movement.Move(direction.normalized, moveSpeed, _rigidbody2D);
                return false;
            }
            else
            {
                Movement.Move(Vector2.zero, moveSpeed, _rigidbody2D);
                return true;
            }
        }

        public void Follow(Transform target, float followDistance)
        {
            Vector2 direction = Movement.CoordinatesToFollowPlayer(transform, target, followDistance);
            Movement.Move(direction, moveSpeed, _rigidbody2D);
        }

        public void MoveToBed(Vector2 bedPosition)
        {
            if (MoveTowards(bedPosition))
            {
                _rigidbody2D.linearVelocity = Vector2.zero;
                transform.position = bedPosition;
                _rigidbody2D.rotation = -90f;
            }
        }

        public bool WalkOut(float exitX = -11f)
        {
            Movement.Move(Vector2.left, moveSpeed, _rigidbody2D);
            return _rigidbody2D.position.x < exitX;
        }

        public void ResetRotation()
        {
            _rigidbody2D.rotation = 0f;
        }

    }
}