using UnityEngine;

namespace Assets.Script
{
    public class InteractionDetector : MonoBehaviour
    {
        [SerializeField] private Wave wave;
        [SerializeField] private float distanceNearPlayer = 1.5f;

        public Room CurrentRoom { get; private set; }
        public Patient PreselectedPatient { get; private set; }

        private void Start()
        {
            if (wave == null)
            {
                Debug.LogError("Référence Wave manquante sur InteractionDetector.");
            }
        }

        public void UpdatePreselection(bool canPreselect)
        {
            Patient closest = canPreselect ? FindClosestWaitingPatient() : null;

            if (PreselectedPatient == closest) return;

            if (PreselectedPatient != null)
            {
                PreselectedPatient.SetPreselected(false);
            }

            PreselectedPatient = closest;

            if (PreselectedPatient != null)
            {
                PreselectedPatient.SetPreselected(true);
            }
        }

        private Patient FindClosestWaitingPatient()
        {
            if (wave == null) return null;

            Patient closest = null;
            float closestDistance = distanceNearPlayer;

            foreach (Patient patient in wave.Patients)
            {
                if (patient == null || patient.State != PatientStates.Waiting) continue;

                float distance = Vector2.Distance(transform.position, patient.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closest = patient;
                }
            }

            return closest;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Room") && other.TryGetComponent<Room>(out var room))
            {
                CurrentRoom = room;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Room") && other.TryGetComponent<Room>(out var room) && room == CurrentRoom)
            {
                CurrentRoom = null;
            }
        }
    }
}