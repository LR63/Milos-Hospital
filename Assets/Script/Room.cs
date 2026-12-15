using TMPro;
using UnityEngine;

namespace Script
{
    public class Room : MonoBehaviour
    {
        
        public bool isOccupied = false;
        public Transform bed;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (bed == null)
            {
                Debug.LogError("Bed not found in room.");
            }
        }

        // Update is called once per frame
        void Update()
        {
            
        }
    }
}