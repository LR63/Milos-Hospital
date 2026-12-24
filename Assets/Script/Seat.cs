using UnityEngine;

namespace Assets.Script
{
    public record Seat
    {
        public bool IsOccupied { get; set; }
        public GameObject SeatObject { get; set; }

    }
}
