using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.Script
{
    using System;
    using UnityEngine;

    namespace Assets.Script
    {
        public class MiniGameSession
        {
            public Room Room { get; }
            public EnterMiniGame TriggerZone { get; }
            public Patient Patient { get; }
            public bool IsPatientReady { get; private set; }


            public MiniGameSession(Room room, EnterMiniGame triggerZone, Patient patient)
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
                if (MiniGameManager.Instance.State != MiniGameStates.Waiting) return;

                if (TriggerZone.TryGetComponent<SpriteRenderer>(out var renderer))
                {
                    renderer.enabled = true;
                }
                MiniGameManager.Instance.OpenMinigame();
            }

            public void OnPlayerExitedZone()
            {
                if (MiniGameManager.Instance.State != MiniGameStates.Playing) return;
                MiniGameManager.Instance.HideMinigame();
            }

            public void Complete()
            {
                Patient.Heal();
                Close();
            }

            public void Close()
            {
                MiniGameManager.Instance.State = MiniGameStates.Waiting;
                IsPatientReady = false;
                TriggerZone.gameObject.SetActive(false);
            }
        }
    }
}
