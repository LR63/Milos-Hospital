using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets.Script
{
    public class Room : MonoBehaviour
    {
        public bool isOccupied = false;
        public Transform bed;

        void Start()
        {
            if (bed == null)
            {
                Debug.LogError("Bed not found in room.");
            }
        }

        /* A gerer directement dans le MiniGameSession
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
        */
    }
}