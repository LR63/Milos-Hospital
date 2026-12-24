using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace Assets.Script
{
    [RequireComponent(typeof(PlayerMovement))]
    public class Player : MonoBehaviour
    {
        [Header("Références")]
        [FormerlySerializedAs("Interaction")]
        [SerializeField] private TMP_Text interactionText;

        [Header("Paramètres")]
        [SerializeField] private float followDistance = 1.5f;

        private Patient _actualPatient; // Patient actuellement guidé par le joueur

        private Patient _preselectedPatient;
        private Room _currentRoom;

        private PlayerMovement _movement;
        private InputAction _interactAction;
        private bool _lastCanDropState;

        public bool IsGuidingPatient => _actualPatient != null;
        public bool CanDropPatient => IsGuidingPatient && _currentRoom != null && !_currentRoom.IsOccupied;
        private Game game;

        private void Awake()
        {
            _movement = GetComponent<PlayerMovement>();
            game = FindAnyObjectByType<Game>();
        }

        private void Start()
        {
            _interactAction = InputSystem.actions.FindAction("Interact");
            if (_interactAction == null)
            {
                throw new NullReferenceException("InputAction 'Interact' introuvable.");
            }

            if (interactionText == null)
            {
                Debug.LogError("TMP_Text component not found on Player.");
            }
            else
            {
                interactionText.SetText("");
            }
        }

        private void Update()
        {
            UpdateInteraction();

            if (_interactAction.WasPressedThisFrame())
            {
                HandleInteraction();
            }
        }

        public void SetCanMove(bool canMove)
        {
            _movement.canMove = canMove;
        }

        public void SetPreselectedPatient(Patient patient)
        {
            if (_preselectedPatient == patient) return;

            if (_preselectedPatient != null)
            {
                _preselectedPatient.SetPreselected(false);
            }

            _preselectedPatient = patient;

            if (_preselectedPatient != null)
            {
                _preselectedPatient.SetPreselected(true);
            }
        }

        private void HandleInteraction()
        {
            if (IsGuidingPatient)
            {
                TryDropPatientInRoom();
            }
            else if (_preselectedPatient != null)
            {
                PickUpPatient(_preselectedPatient);
            }
        }

        private void PickUpPatient(Patient patient)
        {
            _actualPatient = patient;
            SetPreselectedPatient(null);
            _actualPatient.StartFollowing(transform, followDistance);
        }

        private void TryDropPatientInRoom()
        {
            if (!CanDropPatient) return;

            _actualPatient.AssignToRoom(_currentRoom);
            game.StartMiniGameSession(_currentRoom, _actualPatient);
            _actualPatient = null;
        }

        private void UpdateInteraction()
        {
            if (interactionText == null) return;

            bool canDrop = CanDropPatient;
            if (canDrop != _lastCanDropState) // Pour éviter de mettre à jour le texte inutilement
            {
                _lastCanDropState = canDrop;
                interactionText.SetText(canDrop ? "E" : "");
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Room")) return;

            if (!other.TryGetComponent<Room>(out var room))
            {
                throw new NullReferenceException("Composant Room introuvable sur l'objet tagué 'Room'.");
            }
            _currentRoom = room;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Room")) return;

            if (other.TryGetComponent<Room>(out var room))
            {
                if (room == _currentRoom)
                {
                    _currentRoom = null;
                }
            }
        }
    }
}