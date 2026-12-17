using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets.Script
{
    public class Room : MonoBehaviour
    {
        public bool isOccupied = false;
        public Transform bed;
        public GameObject miniGameZone;
        private EnterMiniGame _enterMiniGame;
        public Patient CurrentPatient { get; private set; }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (miniGameZone == null)
            {
                Debug.LogError("Mini game Zone not found in room.");
            }
            if (bed == null)
            {
                Debug.LogError("Bed not found in room.");
            }
            _enterMiniGame = miniGameZone.GetComponent<EnterMiniGame>();
            if (_enterMiniGame == null)
            {
                Debug.LogError("Enter Mini Game Script not found in room.");
            }
            _enterMiniGame.manager = FindAnyObjectByType<MinigameManager>();
            if (_enterMiniGame.manager == null)
            {
                Debug.LogError("Mini game manager Script not found in scene.");
            }
        }

        public void HandleMiniGameZone()
        {
            if (isOccupied)
            {
                miniGameZone.SetActive(true);
                miniGameZone.GetComponent<SpriteRenderer>().enabled = false;
                miniGameZone.GetComponent<EnterMiniGame>().Room = this;
            }
            else
            {
                miniGameZone.SetActive(false);
            }
        }

        public void AssignPatient(Patient patient)
        {
            CurrentPatient = patient;
            isOccupied = true;
            HandleMiniGameZone();
        }

        public void CompleteTreatment()
        {
            if (CurrentPatient != null)
            {
                CurrentPatient.Heal(); 
                CurrentPatient = null;
            }

            isOccupied = false;
            HandleMiniGameZone();
        }
    }
}