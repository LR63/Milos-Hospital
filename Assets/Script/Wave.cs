using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace Assets.Script
{
    public class Wave : MonoBehaviour
    {
        [SerializeField] private Patient patientPrefab;
        [SerializeField] private TMP_Text waveNumberText;
        [SerializeField] private TMP_Text remainingPatientsText;
        [SerializeField] private WaitingRoom waitingRoom;

        private int _waveNumber = 0;
        private int _patientsToSpawn = 0;
        public List<Patient> Patients { get; private set; } = new();

        private float _timeSinceLastPatient = 0f;
        private float _timeBeforeNextPatient = 0f;

        private void Update()
        {
            HandleWaveSpawning();
            DeleteExitedPatients();
        }

        private void HandleWaveSpawning()
        {
            _timeSinceLastPatient += Time.deltaTime;

            if (_patientsToSpawn > 0 && _timeSinceLastPatient > _timeBeforeNextPatient && waitingRoom.GetFirstEmpty() != null)
            {
                _timeSinceLastPatient = 0f;
                _timeBeforeNextPatient = UnityEngine.Random.Range(1f, 3f);
                GeneratePatient();
                _patientsToSpawn--;
            }

            remainingPatientsText.SetText("Patients restants: {0}", _patientsToSpawn);

            if (Patients.Count == 0 && _patientsToSpawn == 0)
            {
                _waveNumber++;
                waveNumberText.SetText("Vague: {0}", _waveNumber);
                _patientsToSpawn = 4 + _waveNumber;
            }
        }

        private void DeleteExitedPatients()
        {
            for (int i = Patients.Count - 1; i >= 0; i--)
            {
                if (Patients[i].State == PatientStates.Exited)
                {
                    Destroy(Patients[i].gameObject);
                    Patients.RemoveAt(i);
                }
            }
        }

        private void GeneratePatient()
        {
            Patient newPatient = Instantiate(patientPrefab, Vector2.zero, Quaternion.identity);
            newPatient.WaitingRoom = waitingRoom;
            Patients.Add(newPatient);
        }
    }
}