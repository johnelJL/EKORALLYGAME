using UnityEngine;

namespace DrivingBatteryCharger.Input
{
    public class PlayerInputReader : MonoBehaviour
    {
        [Header("Axis names (legacy Input Manager)")]
        [SerializeField] private string wheelAxis = "Wheel";
        [SerializeField] private string steerAxis = "Horizontal";
        [SerializeField] private string accelerateAxis = "Vertical";
        [SerializeField] private string brakeAxis = "Brake";

        public float Steer { get; private set; }
        public float Throttle { get; private set; }
        public float Brake { get; private set; }
        public float WheelAngleDegrees { get; private set; }

        private void Update()
        {
            var steer = ReadSteer();
            var throttleBrake = Input.GetAxisRaw(accelerateAxis);
            var brakeAxisValue = Mathf.Max(0f, Input.GetAxisRaw(brakeAxis));

            if (Input.GetKey(KeyCode.W)) throttleBrake = Mathf.Max(throttleBrake, 1f);
            if (Input.GetKey(KeyCode.S)) throttleBrake = Mathf.Min(throttleBrake, -1f);

            Throttle = Mathf.Clamp01(Mathf.Max(0f, throttleBrake));
            Brake = Mathf.Clamp01(Mathf.Max(-throttleBrake, brakeAxisValue));

            Steer = ApplyDeadzone(steer) * CalibrationSettings.SteerSensitivity;
            Steer = Mathf.Clamp(Steer, -1f, 1f);

            WheelAngleDegrees = Steer * 450f;
        }

        private float ReadSteer()
        {
            float wheelValue = 0f;
            bool wheelPresent = true;

            try
            {
                wheelValue = Input.GetAxisRaw(wheelAxis);
            }
            catch
            {
                wheelPresent = false;
            }

            if (!wheelPresent || Mathf.Abs(wheelValue) < 0.001f)
            {
                wheelValue = Input.GetAxisRaw(steerAxis);

                if (Input.GetKey(KeyCode.A)) wheelValue = -1f;
                if (Input.GetKey(KeyCode.D)) wheelValue = 1f;
            }

            return wheelValue;
        }

        private static float ApplyDeadzone(float v)
        {
            return Mathf.Abs(v) < CalibrationSettings.Deadzone ? 0f : v;
        }
    }
}
