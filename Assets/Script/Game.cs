using Script;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Script
{
    public class Game : MonoBehaviour
    {
        public Patient patientPrefab;
        public GameObject endMenu;
        public WaitingRoom waitingRoom;
        private int _waveNumber = 0;
        private int _remainingPatients = 0;
        private List<Patient> _patients = new();

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            GeneratePatients();
            /*
            Patient patientTest = Instantiate(patientPrefab, new Vector2(0, 0), Quaternion.identity);
            patientTest.WaitingRoom = waitingRoom;
            patientTest.state = PatientStates.Waiting;
            */
        }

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
            if (_remainingPatients == 0)
            {
                _waveNumber++;
                GeneratePatients();
            }
        }

        void GeneratePatients()
        {
            for (int i = 0; i < 4 + _waveNumber; i++)
            {
                Patient newPatient = Instantiate(patientPrefab, new Vector2(i*2, 0), Quaternion.identity);
                newPatient.WaitingRoom = waitingRoom;
                _patients.Add(newPatient);
            }
            _remainingPatients = _patients.Count;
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
                        _remainingPatients--;
                        _patients.Remove(patient);
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
