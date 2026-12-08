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
                        if (!_onePatientIsReady && (_playerTransform.position - patient.transform.position).magnitude < distanceNearPlayer)
                        {
                            patient.CanBePicked = true;
                            _onePatientIsReady = true;
                        } else if (patient.CanBePicked &&
                                   (_playerTransform.position - patient.transform.position).magnitude >
                                   distanceNearPlayer)
                        {
                            patient.CanBePicked = false;
                            _onePatientIsReady = false;
                        }

                        if (patient.CanBePicked && _player.isInteracting)
                        {
                            patient.state = PatientStates.FollowingPlayer;
                        }
                        break;
                    case PatientStates.FollowingPlayer:
                        patient.SelfDirection = Movement.CoordinatesToFollowPlayer(patient.transform,_playerTransform,distanceNearPlayer);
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
