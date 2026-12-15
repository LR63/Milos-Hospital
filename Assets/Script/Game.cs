using System;
using Script;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Assets.Script;


namespace Assets.Script
{
    public class Game : MonoBehaviour
    {
        public GameObject patientPrefab;
        public GameObject roomPrefab;
        public GameObject endMenu;
        private int _waveNumber = 0;
        private int _remainingPatients = 0;
        private readonly List<Patient> _patients = new();
        private PlayerMovement _player;
        private readonly List<Room> _rooms = new();

        private bool _onePatientIsReady = false;
        
        public float distanceNearPlayer = 1.5f;
        
        private Transform _playerTransform;
        public MinigameManager minigameManager;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            GeneratePatients();
            GenerateRooms();
            // GameObject patientTest = Instantiate(patientPrefab, new Vector2(0, 0), Quaternion.identity);
            
            _player = FindAnyObjectByType<PlayerMovement>();
            _playerTransform = _player.transform;
        }

        public void EndGame()
        {
            Debug.Log("Game Over");
            var milo = FindAnyObjectByType<PlayerMovement>();
            milo.canMove = false;
            endMenu.SetActive(true);
        }

        // Update is called once per frame
        void Update()
        {
            UpdatePatients();
            if (_remainingPatients == 0)
            {
                _waveNumber++;
                GeneratePatients();
            }
        }

        void GeneratePatients()
        {
            for (int i = 0; i < 4 + _waveNumber; i++)
            {
                var newPatient = Instantiate(patientPrefab, new Vector2(i*2, 0), Quaternion.identity);
                _patients.Add(newPatient.GetComponent<Patient>());
            }
            _remainingPatients = _patients.Count;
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
                        if (!_onePatientIsReady && distance < distanceNearPlayer)
                        {
                            patient.preselected = true;
                            _onePatientIsReady = true;
                        // If the patient is preselected but the player is now too far
                        } else if (patient.preselected && distance > distanceNearPlayer)
                        {
                            patient.preselected = false;
                            _onePatientIsReady = false;
                        }
                        // If the patient is preselected and the player is interacting with it
                        if (patient.preselected && _player.isInteracting)
                        {
                            patient.state = PatientStates.FollowingPlayer;
                            patient.preselected = false;
                        }
                        break;
                    
                    case PatientStates.FollowingPlayer:
                        // If the patient is being dropped by the player
                        if (_player.canDropPatient && _player.isInteracting)
                        {
                            patient.state = PatientStates.Laying;
                            patient.assignedRoom = _player.currentRoom;
                            patient.assignedRoom.isOccupied = true;
                            _player.canDropPatient = false;
                            _player.IsGuidingAPatient = false;
                            _onePatientIsReady = false;
                        }
                        // Else, the patient follows the player
                        else
                        {
                            patient.SelfDirection = Movement.CoordinatesToFollowPlayer(patient.transform,_playerTransform,distanceNearPlayer);
                        }
                        break;
                    case PatientStates.Exited:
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
            for (var i = 0; i < 2 ; i++)
            {
                var newRoom = Instantiate(roomPrefab, new Vector2(6.17f-i*5.5f, 3), Quaternion.identity);
                _rooms.Add(newRoom.GetComponent<Room>());
            }
            for (var i = 0; i < 2 ; i++)
            {
                var newRoom = Instantiate(roomPrefab, new Vector2(6.17f-i*5.5f, -3), Quaternion.identity);
                _rooms.Add(newRoom.GetComponent<Room>());
            }
        }
    }
}
