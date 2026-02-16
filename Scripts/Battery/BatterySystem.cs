using DrivingBatteryCharger.GameState;
using DrivingBatteryCharger.Input;
using DrivingBatteryCharger.Vehicle;
using UnityEngine;

namespace DrivingBatteryCharger.Battery
{
    public class BatterySystem : MonoBehaviour
    {
        [SerializeField] private PlayerVehicleController vehicle;

        private float batteryPercent;
        private float previousWheelAngle;
        private float wheelGainBudgetThisSecond;
        private float wheelGainSecondTimer;

        public float BatteryPercent => batteryPercent;

        private void Start()
        {
            batteryPercent = 0f;
            previousWheelAngle = vehicle != null ? vehicle.WheelAngleDegrees : 0f;
            wheelGainBudgetThisSecond = CalibrationSettings.WheelGainCapPerSecond;
        }

        private void Update()
        {
            if (vehicle == null || RaceGameState.Instance == null || !RaceGameState.Instance.IsRunActive)
            {
                return;
            }

            RegenerateWheelBudget();

            float distanceDelta = vehicle.CurrentSpeed * Time.deltaTime;
            float distGain = CalibrationSettings.KDist * distanceDelta;

            float currentWheel = vehicle.WheelAngleDegrees;
            float wheelDelta = Mathf.Abs(currentWheel - previousWheelAngle);
            previousWheelAngle = currentWheel;

            float wheelGain = 0f;
            if (vehicle.CurrentSpeed > CalibrationSettings.MinSpeed)
            {
                wheelGain = CalibrationSettings.KWheel * wheelDelta;
                wheelGain = Mathf.Min(wheelGain, wheelGainBudgetThisSecond);
                wheelGainBudgetThisSecond -= wheelGain;
            }

            batteryPercent = Mathf.Clamp(batteryPercent + distGain + wheelGain, 0f, 100f);
            RaceGameState.Instance.SetBattery(batteryPercent);
        }

        public void ApplyPenalty(float amount)
        {
            batteryPercent = Mathf.Clamp(batteryPercent - Mathf.Abs(amount), 0f, 100f);
            RaceGameState.Instance?.SetBattery(batteryPercent);
        }

        private void RegenerateWheelBudget()
        {
            wheelGainSecondTimer += Time.deltaTime;
            if (wheelGainSecondTimer < 1f)
            {
                return;
            }

            wheelGainSecondTimer = 0f;
            wheelGainBudgetThisSecond = CalibrationSettings.WheelGainCapPerSecond;
        }
    }
}
