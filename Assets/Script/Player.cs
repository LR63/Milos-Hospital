using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace Assets.Script
{
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(InteractionDetector))]
    public class Player : MonoBehaviour
    {
        [Header("Références")]
        [FormerlySerializedAs("Interaction")]
        [SerializeField] private TMP_Text interactionText;

        [Header("Paramètres")]
        [SerializeField] private float followDistance = 1.5f;

        private Patient _actualPatient; // Patient actuellement guidé par le joueur

        private PlayerMovement _movement;
        private InteractionDetector _detector;
        private InputAction _interactAction;
        private bool _lastCanDropState;

        public bool IsGuidingPatient => _actualPatient != null;
        public bool CanDropPatient => IsGuidingPatient && _detector.CurrentRoom != null && !_detector.CurrentRoom.IsOccupied;
        private Game game;

        private void Awake()
        {
            _movement = GetComponent<PlayerMovement>();
            _detector = GetComponent<InteractionDetector>();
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
            _detector.UpdatePreselection(!IsGuidingPatient);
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
        private void HandleInteraction()
        {
            if (IsGuidingPatient)
            {
                TryDropPatientInRoom();
            }
            else if (_detector.PreselectedPatient != null)
            {
                PickUpPatient(_detector.PreselectedPatient);
            }
        }

        private void PickUpPatient(Patient patient)
        {
            _actualPatient = patient;
            _detector.UpdatePreselection(false);
            _actualPatient.StartFollowing(transform, followDistance);
        }

        private void TryDropPatientInRoom()
        {
            if (!CanDropPatient) return;

            Room targetRoom = _detector.CurrentRoom;
            _actualPatient.AssignToRoom(targetRoom);
            game.StartMiniGameSession(targetRoom, _actualPatient);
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
    }
}