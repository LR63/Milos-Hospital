using UnityEngine;

namespace Assets.Script
{
    public class Room : MonoBehaviour
    {
        [SerializeField] private Transform bed;
        public bool IsOccupied { get; set;} = false;
        public Vector2 BedPosition => bed.position;

        void Start()
        {
            if (bed == null)
            {
                Debug.LogError("Bed not found in room.");
            }
        }
    }
}