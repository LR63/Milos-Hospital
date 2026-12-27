using System;
using UnityEngine;

namespace Assets.Script
{
    public class MiniGameSession
    {
        public Room Room { get; }
        public MiniGameTrigger TriggerZone { get; }
        public Patient Patient { get; }
        public bool IsPatientReady { get; private set; }


        public MiniGameSession(Room room, MiniGameTrigger triggerZone, Patient patient)
        {
            if (room == null) throw new ArgumentNullException(nameof(room));
            if (triggerZone == null) throw new ArgumentNullException(nameof(triggerZone));
            if (patient == null) throw new ArgumentNullException(nameof(patient));

            Room = room;
            TriggerZone = triggerZone;
            Patient = patient;
        }

        public void Start()
        {
            IsPatientReady = false;
            TriggerZone.gameObject.SetActive(true);
            Room.IsOccupied = true;
            if (TriggerZone.TryGetComponent<SpriteRenderer>(out var renderer))
            {
                renderer.enabled = false;
            }
        }

        // Appelé quand le patient atteint physiquement le lit
        public void NotifyPatientOnBed()
        {
            IsPatientReady = true;
        }

        public void OnPlayerEnteredZone()
        {
            if (MiniGameManager.Instance.IsPlaying == true && MiniGameManager.Instance.CurrentSession != this) return;

            if (TriggerZone.TryGetComponent<SpriteRenderer>(out var renderer))
            {
                renderer.enabled = true;
            }
            MiniGameManager.Instance.OpenMinigame(this);
        }

        public void OnPlayerExitedZone()
        {
            if (MiniGameManager.Instance.IsPlaying == false) return;
            if (MiniGameManager.Instance.CurrentSession != this) return;
            MiniGameManager.Instance.HideMinigame();
        }

        public void Complete()
        {
            Patient.Heal();
        }

        public void Close()
        {
            IsPatientReady = false;
            TriggerZone.gameObject.SetActive(false);
            Room.IsOccupied = false;
        }
    }
}
