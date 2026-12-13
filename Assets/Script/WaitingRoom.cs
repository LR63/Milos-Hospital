using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.Script
{
    public class WaitingRoom : MonoBehaviour
    {
        private List<Seat> Seats;

        private void Start()
        {
            Seats = new List<Seat>();
            foreach (Transform child in transform)
            {
                Seats.Add(new Seat
                {
                    SeatObject = child.gameObject,
                    IsOccupied = false
                });
            }
        }

        public Seat GetFirstEmpty()
        {
            return Seats.Find(seat => !seat.IsOccupied);
        }
    }
}
