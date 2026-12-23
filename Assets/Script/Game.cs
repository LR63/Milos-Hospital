using System;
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

        private int _waveNumber = 0;
        private int _patientsToSpawn = 0;
        private readonly List<Patient> _patients = new();

        private float _timeSinceLastPatient = 0f;
        private float _timeBeforeNextPatient = 0f;
        private bool _isGameOver = false;
        private readonly Dictionary<Room, EnterMiniGame> _roomDictionary = new(); // Dictionnaire pour associer chaque Room à son EnterMiniGame

        private Player _player;

        private void Start()
        {
            GenerateRooms();
            _player = FindAnyObjectByType<Player>();
            if (_player == null)
            {
                Debug.LogError("Player introuvable dans la scène.");
            }
        }

        public void EndGame()
        {
            if (_isGameOver) return;
            _isGameOver = true;

            Debug.Log("Game Over");
            if (_player != null)
            {
                _player.SetCanMove(false);
            }
            endMenu.SetActive(true);
        }

        private void Update()
        {
            UpdatePreselection();
            HandleWaveSpawning();
        }

        private void HandleWaveSpawning()
        {
            _timeSinceLastPatient += Time.deltaTime;

            if (_patientsToSpawn > 0 && _timeSinceLastPatient > _timeBeforeNextPatient && waitingRoom.GetFirstEmpty() != null)
            {
                _timeSinceLastPatient = 0f;
                _timeBeforeNextPatient = UnityEngine.Random.Range(1f, 3f);
                GeneratePatient();
                _patientsToSpawn--;
            }

            remainingPatientsText.SetText("Patients restants: {0}", _patientsToSpawn);

            if (_patients.Count == 0 && _patientsToSpawn == 0)
            {
                _waveNumber++;
                waveNumberText.SetText("Vague: {0}", _waveNumber);
                _patientsToSpawn = 4 + _waveNumber;
            }
        }

        private void GeneratePatient()
        {
            Patient newPatient = Instantiate(patientPrefab, Vector2.zero, Quaternion.identity);
            newPatient.WaitingRoom = waitingRoom;
            _patients.Add(newPatient);
        }

        private void UpdatePreselection()
        {
            Patient closestWaitingPatient = null;
            float closestDistance = distanceNearPlayer;
            bool canPreselect = _player != null && !_player.IsGuidingPatient;

            for (int i = _patients.Count - 1; i >= 0; i--)
            {
                Patient patient = _patients[i];

                if (patient.State == PatientStates.Exited)
                {
                    _patients.RemoveAt(i);
                    continue;
                }

                if (canPreselect && patient.State == PatientStates.Waiting)
                {
                    float distance = Vector2.Distance(_player.transform.position, patient.transform.position);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestWaitingPatient = patient;
                    }
                }
            }

            if (_player != null)
            {
                _player.SetPreselectedPatient(closestWaitingPatient);
            }
        }

        private void GenerateRooms()
        {
            for (int i = 0; i < 2; i++)
            {
                var topRoom = Instantiate(roomPrefab, new Vector2(14f - i * 9.5f, 8f), Quaternion.identity);
                var topRoomScript = topRoom.GetComponent<Room>();
                _roomDictionary[topRoomScript] = topRoom.GetComponentInChildren<EnterMiniGame>(true);

                var bottomRoom = Instantiate(roomPrefab, new Vector2(14f - i * 9.5f, -8f), Quaternion.identity);
                var bottomRoomScript = bottomRoom.GetComponent<Room>();
                _roomDictionary[bottomRoomScript] = bottomRoom.GetComponentInChildren<EnterMiniGame>(true);
            }
        }

        public void StartMiniGameSession(Room room, Patient patient)
        {
            var triggerZone = _roomDictionary[room];
            var session = new MiniGameSession(room, triggerZone, patient);
            triggerZone.Session = session;
            session.Start();
        }
    }
}