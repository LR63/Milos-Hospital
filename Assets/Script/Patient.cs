using UnityEngine;
using UnityEngine.Serialization;
using static Script.PatientStates;
using TMPro;
using Unity.VisualScripting;

namespace Script
{
    public class Patient : MonoBehaviour
    {
        [Header("Paramètres")] [Range(0f, 10f)]
        public float moveSpeed = 7f;

        public PatientStates state;
        public float timeBeforeDeath = 10f;
        public float distanceToBed = 1.5f;

        public bool preselected = false;

        [Header("Prefab Pablo")] public GameObject PabloPrefab;

        private Rigidbody2D _rigidbody2D;
        private float timer = 0f;
        public TMP_Text TimerText;
        public TMP_Text Interaction;

        public Vector2 SelfDirection { get; set; }
        public Room assignedRoom;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
            if (TimerText == null || Interaction == null)
            {
                Debug.LogError("TMP_Text component not found in children.");
            }

            SelfDirection = Vector2.zero;
        }

        // Update is called once per frame
        private void Update()
        {
            Interaction.SetText(preselected ? "E" : "");
            switch (state)
            {
                case Waiting:
                    // Waiting for an empty room
                    timer += Time.deltaTime;
                    if (timer > timeBeforeDeath)
                    {
                        state = Dead;
                    }

                    if (timeBeforeDeath - timer < 0) TimerText.SetText("0");
                    else TimerText.SetText("{0:0}", timeBeforeDeath - timer);
                    break;
                case FollowingPlayer:
                    Debug.Log("FollowingPlayer");
                    TimerText.SetText("");
                    Movement.Move(SelfDirection, moveSpeed, _rigidbody2D);
                    break;
                case Laying:
                    Debug.Log("Laying");
                    var toBed = (Vector2)assignedRoom.bed.position - _rigidbody2D.position;
                    if (toBed.magnitude > distanceToBed)
                    {
                        SelfDirection = toBed.normalized;
                        Movement.Move(SelfDirection, moveSpeed, _rigidbody2D);
                    }
                    else
                    {
                        _rigidbody2D.linearVelocity = Vector2.zero;
                        transform.position = new Vector2(assignedRoom.bed.position.x, assignedRoom.bed.position.y);
                        _rigidbody2D.rotation = -90;
                    }
                    // Waiting for treatment
                    break;
                case Dead:
                    // Dead
                    _ = Instantiate(PabloPrefab, transform.position, Quaternion.identity);
                    state = Exited;
                    break;
                case Running:
                    // Panic
                    break;
                case WalkingOut:
                    // Leaving after treatment
                    Movement.Move(new Vector2(-1, 0), moveSpeed, _rigidbody2D);
                    if (_rigidbody2D.position.x < -11) state = Exited;
                    break;
                case Exited:
                    // Ready to be removed from the list
                    Destroy(this.gameObject);
                    break;
                default:
                    Debug.Log("c'est pas normal");
                    break;
            }
        }
    }
}