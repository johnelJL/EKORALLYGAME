using DrivingBatteryCharger.GameState;
using DrivingBatteryCharger.Input;
using UnityEngine;

namespace DrivingBatteryCharger.Vehicle
{
    [RequireComponent(typeof(PlayerInputReader))]
    public class PlayerVehicleController : MonoBehaviour
    {
        [Header("Forward motion")]
        [SerializeField] private float baseSpeed = 15f;
        [SerializeField] private float maxSpeed = 40f;
        [SerializeField] private float accelRate = 20f;
        [SerializeField] private float brakeRate = 30f;

        [Header("Steering")]
        [SerializeField] private float laneHalfWidth = 3.5f;
        [SerializeField] private float lateralSpeed = 7.5f;

        [Header("Collision")]
        [SerializeField] private float batteryPenaltyOnHit = 12f;
        [SerializeField] private LayerMask hazardMask;

        private PlayerInputReader input;
        private float currentSpeed;
        private float distanceTravelled;

        public float CurrentSpeed => currentSpeed;
        public float DistanceTravelled => distanceTravelled;
        public float WheelAngleDegrees => input != null ? input.WheelAngleDegrees : 0f;

        private void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            currentSpeed = baseSpeed;
        }

        private void Update()
        {
            if (RaceGameState.Instance == null || !RaceGameState.Instance.IsRunActive)
            {
                return;
            }

            var targetSpeed = Mathf.Lerp(baseSpeed, maxSpeed, input.Throttle);
            targetSpeed = Mathf.Max(0f, targetSpeed - input.Brake * brakeRate);
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, accelRate * Time.deltaTime);

            var pos = transform.position;
            pos.z += currentSpeed * Time.deltaTime;
            pos.x += input.Steer * lateralSpeed * Time.deltaTime;
            pos.x = Mathf.Clamp(pos.x, -laneHalfWidth, laneHalfWidth);
            transform.position = pos;

            distanceTravelled += currentSpeed * Time.deltaTime;
        }

        private void OnTriggerEnter(Collider other)
        {
            if ((hazardMask.value & (1 << other.gameObject.layer)) == 0)
            {
                return;
            }

            RaceGameState.Instance?.RegisterCollision(batteryPenaltyOnHit);
        }
    }
}
