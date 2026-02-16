using DrivingBatteryCharger.Input;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DrivingBatteryCharger.UI
{
    public class CalibrationMenuController : MonoBehaviour
    {
        [SerializeField] private Slider steerSensitivity;
        [SerializeField] private Slider deadzone;
        [SerializeField] private Slider kDist;
        [SerializeField] private Slider kWheel;
        [SerializeField] private Slider minSpeed;
        [SerializeField] private Slider wheelGainCap;

        private void Start()
        {
            steerSensitivity.value = CalibrationSettings.SteerSensitivity;
            deadzone.value = CalibrationSettings.Deadzone;
            kDist.value = CalibrationSettings.KDist;
            kWheel.value = CalibrationSettings.KWheel;
            minSpeed.value = CalibrationSettings.MinSpeed;
            wheelGainCap.value = CalibrationSettings.WheelGainCapPerSecond;
        }

        public void Apply()
        {
            CalibrationSettings.SteerSensitivity = steerSensitivity.value;
            CalibrationSettings.Deadzone = deadzone.value;
            CalibrationSettings.KDist = kDist.value;
            CalibrationSettings.KWheel = kWheel.value;
            CalibrationSettings.MinSpeed = minSpeed.value;
            CalibrationSettings.WheelGainCapPerSecond = wheelGainCap.value;
            CalibrationSettings.Save();
        }

        public void StartGame()
        {
            Apply();
            SceneManager.LoadScene("Game");
        }

        public void BackToMenu()
        {
            SceneManager.LoadScene("Menu");
        }
    }
}
