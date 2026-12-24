using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Assets.Script
{
    public class Game : MonoBehaviour
    {
        [SerializeField] private GameObject roomPrefab;
        [SerializeField] private GameObject endMenu;
        [SerializeField] private float distanceNearPlayer = 1.5f;
        [SerializeField] private Wave Wave;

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
        }

        private void UpdatePreselection()
        {
            Patient closestWaitingPatient = null;
            float closestDistance = distanceNearPlayer;
            bool canPreselect = _player != null && !_player.IsGuidingPatient;

            foreach (Patient patient in Wave.Patients)
            {
                if (patient.State == PatientStates.Exited)
                {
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