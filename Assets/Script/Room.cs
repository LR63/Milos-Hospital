using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace Script
{
    public class Room : MonoBehaviour
    {
        
        public bool isOccupied = false;
        public Transform bed;
        public GameObject miniGameZone;
        private EnterMiniGame _enterMiniGame;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (miniGameZone == null)
            {
                Debug.LogError("Mini game not found in room.");
            }
            if (bed == null)
            {
                Debug.LogError("Bed not found in room.");
            }
            _enterMiniGame = miniGameZone.GetComponent<EnterMiniGame>();
            if (_enterMiniGame == null)
            {
                Debug.LogError("Mini game not found in room.");
            }
            _enterMiniGame.manager = FindAnyObjectByType<MinigameManager>();
            if (_enterMiniGame.manager == null)
            {
                Debug.LogError("Mini game manager not found.");
            }
        }

        // Update is called once per frame
        void Update()
        {
            if (isOccupied)
            {
                miniGameZone.SetActive(true);
            }
            else
            {
                miniGameZone.SetActive(false);
            }
        }
    }
}