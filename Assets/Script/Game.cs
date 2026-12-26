using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Assets.Script
{
    public class Game : MonoBehaviour
    {
        [SerializeField] private GameObject roomPrefab;
        [SerializeField] private GameObject endMenu;

        private bool _isGameOver = false;
        private readonly Dictionary<Room, MiniGameTrigger> _roomDictionary = new(); // Dictionnaire pour associer chaque Room à son MiniGameTrigger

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

        private void GenerateRooms()
        {
            for (int i = 0; i < 2; i++)
            {
                var topRoom = Instantiate(roomPrefab, new Vector2(14f - i * 9.5f, 8f), Quaternion.identity);
                var topRoomScript = topRoom.GetComponent<Room>();
                _roomDictionary[topRoomScript] = topRoom.GetComponentInChildren<MiniGameTrigger>(true);

                var bottomRoom = Instantiate(roomPrefab, new Vector2(14f - i * 9.5f, -8f), Quaternion.identity);
                var bottomRoomScript = bottomRoom.GetComponent<Room>();
                _roomDictionary[bottomRoomScript] = bottomRoom.GetComponentInChildren<MiniGameTrigger>(true);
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