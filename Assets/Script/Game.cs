using Script;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace Assets.Script
{
    public class Game : MonoBehaviour
    {
        public Patient patientPrefab;
        public GameObject endMenu;
        public TMP_Text waveNumberText;
        public TMP_Text remainingPatientsText;
        public WaitingRoom waitingRoom;
        private int _waveNumber = 0;
        private int _remainingPatients = 0;
        private int _patientsToSpawn = 0;
        private List<Patient> _patients = new();
        private float _timeSinceLastPatient = 0f;
        private float _timeBeforeNextPatient = 0f;

        public void EndGame()
        {
            Debug.Log("Game Over");
            var milo = FindAnyObjectByType<PlayerMovement>();
            milo.canMove = false;
            endMenu.SetActive(true);
        }

        // Update is called once per frame
        void Update()
        {
            UpdatePatients();
            if (_patientsToSpawn > 0 && _timeSinceLastPatient > _timeBeforeNextPatient && waitingRoom.GetFirstEmpty() != null)
            {
                _timeSinceLastPatient = 0f;
                _timeBeforeNextPatient = UnityEngine.Random.Range(1f, 3f);
                GeneratePatient();
                _patientsToSpawn--;
            }
            _timeSinceLastPatient += Time.deltaTime;
            _remainingPatients = _patients.Count;
            remainingPatientsText.SetText("Patients restants: {0}", _patientsToSpawn);

            if (_remainingPatients == 0)
            {
                _waveNumber++;
                waveNumberText.SetText("Vague: {0}", _waveNumber);
                _patientsToSpawn = 4 + _waveNumber;
            }
        }

        void GeneratePatient()
        {
            Patient newPatient = Instantiate(patientPrefab, new Vector2(0, 0), Quaternion.identity);
            newPatient.WaitingRoom = waitingRoom;
            _patients.Add(newPatient);
        }

        void UpdatePatients()
        {
            foreach (var patient in _patients.ToList())
            {
                switch (patient.state)
                {
                    case PatientStates.WalkingOut:
                        break;
                    case PatientStates.Exited:
                        _patients.Remove(patient);
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
