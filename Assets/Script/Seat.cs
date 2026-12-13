using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.Script
{
    public record Seat
    {
        public bool IsOccupied { get; set; }
        public GameObject SeatObject { get; set; }

    }
}
