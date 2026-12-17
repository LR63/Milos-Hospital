using System;
using Script;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace Assets.Script
{
    public class Game : MonoBehaviour
    {
        public Patient patientPrefab;
        public GameObject roomPrefab;
        public GameObject endMenu;
        public TMP_Text waveNumberText;
        public TMP_Text remainingPatientsText;
        public WaitingRoom waitingRoom;
        public float distanceNearPlayer = 1.5f;
        public MinigameManager minigameManager;

        private int _waveNumber = 0;
        private int _remainingPatients = 0;
        private int _patientsToSpawn = 0;
        private List<Patient> _patients = new();
        private float _timeSinceLastPatient = 0f;
        private float _timeBeforeNextPatient = 0f;
        private readonly List<Room> _rooms = new();

        private PlayerMovement _player;
        private Transform _playerTransform;
        private bool _onePatientIsReady = false;
        private bool _isGameOver = false;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            GenerateRooms();
            // GameObject patientTest = Instantiate(patientPrefab, new Vector2(0, 0), Quaternion.identity);

            _player = FindAnyObjectByType<PlayerMovement>();
            _playerTransform = _player.transform;
        }

        public void EndGame()
        {
            if (_isGameOver) return;
            _isGameOver = true;
            Debug.Log("Game Over");
            var milo = FindAnyObjectByType<PlayerMovement>();
            milo.canMove = false;
            endMenu.SetActive(true);
        }

        // Update is called once per frame
        void Update()
        {
            UpdatePatients();
            if (_patientsToSpawn > 0 && _timeSinceLastPatient > _timeBeforeNextPatient && waitingRoom.GetFirstEmpty() != null)
            {
                _timeSinceLastPatient = 0f;
                _timeBeforeNextPatient = UnityEngine.Random.Range(1f, 3f);
                GeneratePatient();
                _patientsToSpawn--;
            }
            _timeSinceLastPatient += Time.deltaTime;
            _remainingPatients = _patients.Count;
            remainingPatientsText.SetText("Patients restants: {0}", _patientsToSpawn);

            if (_remainingPatients == 0)
            {
                _waveNumber++;
                waveNumberText.SetText("Vague: {0}", _waveNumber);
                _patientsToSpawn = 4 + _waveNumber;
            }
        }

        void GeneratePatient()
        {
            Patient newPatient = Instantiate(patientPrefab, new Vector2(0, 0), Quaternion.identity);
            newPatient.WaitingRoom = waitingRoom;
            _patients.Add(newPatient);
        }

        void UpdatePatients()
        {
            foreach (var patient in _patients.ToList())
            {
                switch (patient.state)
                {
                    case PatientStates.Waiting:
                        var distance = (_playerTransform.position - patient.transform.position).magnitude;

                        // If the patient is close enough to the player, and no other patient is preselected
                        if (!_onePatientIsReady && !_player.IsGuidingAPatient && distance < distanceNearPlayer)
                        {
                            patient.preselected = true;
                            _onePatientIsReady = true;
                        }
                        // If the patient is preselected but the player is now too far
                        else if (patient.preselected && distance > distanceNearPlayer)
                        {
                            patient.preselected = false;
                            _onePatientIsReady = false;
                        }
                        // If the patient is preselected and the player is interacting with it
                        if (patient.preselected && !_player.IsGuidingAPatient && _player.isInteracting)
                        {
                            patient.state = PatientStates.FollowingPlayer;
                            patient.preselected = false;
                            _player.IsGuidingAPatient = true;
                            _player.isInteracting = false;
                        }
                        break;

                    case PatientStates.FollowingPlayer:
                        // If the patient is being dropped by the player
                        if (_player.canDropPatient && _player.currentRoom != null && !_player.currentRoom.isOccupied && _player.isInteracting)
                        {
                            patient.state = PatientStates.Laying;
                            patient.assignedRoom = _player.currentRoom;
                            patient.assignedRoom.isOccupied = true;
                            patient.assignedRoom.HandleMiniGameZone();
                            _player.canDropPatient = false;
                            _player.IsGuidingAPatient = false;
                            _player.isInteracting = false;
                            _onePatientIsReady = false;
                        }
                        // Else, the patient follows the player
                        else
                        {
                            patient.SelfDirection = Movement.CoordinatesToFollowPlayer(patient.transform, _playerTransform, distanceNearPlayer);
                        }
                        break;
                    case PatientStates.Exited:
                        if (patient.preselected)
                        {
                            patient.preselected = false;
                            _onePatientIsReady = false;
                        }
                        _remainingPatients--;
                        _patients.Remove(patient);
                        break;
                    default:
                        break;
                }
            }
        }

        void GenerateRooms()
        {
            for (var i = 0; i < 2; i++)
            {
                var newRoom = Instantiate(roomPrefab, new Vector2(14f - i * 9.5f, 8f), Quaternion.identity);
                _rooms.Add(newRoom.GetComponent<Room>());
            }
            for (var i = 0; i < 2; i++)
            {
                var newRoom = Instantiate(roomPrefab, new Vector2(14f - i * 9.5f, -8f), Quaternion.identity);
                _rooms.Add(newRoom.GetComponent<Room>());
            }
        }
    }
}