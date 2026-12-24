using UnityEngine;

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
    }
}