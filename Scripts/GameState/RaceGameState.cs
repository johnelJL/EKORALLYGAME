using DrivingBatteryCharger.Battery;
using DrivingBatteryCharger.Input;
using DrivingBatteryCharger.Vehicle;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DrivingBatteryCharger.GameState
{
    public class RaceGameState : MonoBehaviour
    {
        public static RaceGameState Instance { get; private set; }

        [SerializeField] private PlayerVehicleController playerVehicle;
        [SerializeField] private BatterySystem batterySystem;
        [SerializeField] private int maxIntegrity = 3;

        public bool IsRunActive { get; private set; }
        public int Integrity { get; private set; }
        public float BatteryPercent { get; private set; }
        public float Distance => playerVehicle != null ? playerVehicle.DistanceTravelled : 0f;
        public float Speed => playerVehicle != null ? playerVehicle.CurrentSpeed : 0f;
        public Transform PlayerTransform => playerVehicle != null ? playerVehicle.transform : null;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            Integrity = maxIntegrity;
            IsRunActive = true;
        }

        public void RegisterCollision(float batteryPenalty)
        {
            if (!IsRunActive)
            {
                return;
            }

            Integrity = Mathf.Max(0, Integrity - 1);
            batterySystem?.ApplyPenalty(batteryPenalty);

            if (Integrity <= 0)
            {
                EndRun();
            }
        }

        public void SetBattery(float value)
        {
            BatteryPercent = Mathf.Clamp(value, 0f, 100f);
        }

        public void EndRun()
        {
            if (!IsRunActive)
            {
                return;
            }

            IsRunActive = false;
            if (Distance > CalibrationSettings.BestDistance)
            {
                CalibrationSettings.BestDistance = Distance;
                CalibrationSettings.Save();
            }

            SessionResultCache.Distance = Distance;
            SessionResultCache.Battery = BatteryPercent;
            SceneManager.LoadScene("Results");
        }
    }
}
