using UnityEngine;

namespace DrivingBatteryCharger.Input
{
    public static class CalibrationSettings
    {
        private const string SteerSensitivityKey = "cal_steerSensitivity";
        private const string DeadzoneKey = "cal_deadzone";
        private const string KDistKey = "cal_kDist";
        private const string KWheelKey = "cal_kWheel";
        private const string MinSpeedKey = "cal_minSpeed";
        private const string WheelGainCapKey = "cal_wheelGainCap";
        private const string BestScoreKey = "best_distance";

        public static float SteerSensitivity
        {
            get => PlayerPrefs.GetFloat(SteerSensitivityKey, 1.2f);
            set => PlayerPrefs.SetFloat(SteerSensitivityKey, Mathf.Clamp(value, 0.1f, 3f));
        }

        public static float Deadzone
        {
            get => PlayerPrefs.GetFloat(DeadzoneKey, 0.05f);
            set => PlayerPrefs.SetFloat(DeadzoneKey, Mathf.Clamp01(value));
        }

        public static float KDist
        {
            get => PlayerPrefs.GetFloat(KDistKey, 0.02f);
            set => PlayerPrefs.SetFloat(KDistKey, Mathf.Clamp(value, 0f, 1f));
        }

        public static float KWheel
        {
            get => PlayerPrefs.GetFloat(KWheelKey, 0.0015f);
            set => PlayerPrefs.SetFloat(KWheelKey, Mathf.Clamp(value, 0f, 0.02f));
        }

        public static float MinSpeed
        {
            get => PlayerPrefs.GetFloat(MinSpeedKey, 5f);
            set => PlayerPrefs.SetFloat(MinSpeedKey, Mathf.Clamp(value, 0f, 50f));
        }

        public static float WheelGainCapPerSecond
        {
            get => PlayerPrefs.GetFloat(WheelGainCapKey, 0.4f);
            set => PlayerPrefs.SetFloat(WheelGainCapKey, Mathf.Clamp(value, 0.01f, 5f));
        }

        public static float BestDistance
        {
            get => PlayerPrefs.GetFloat(BestScoreKey, 0f);
            set => PlayerPrefs.SetFloat(BestScoreKey, Mathf.Max(0f, value));
        }

        public static void Save()
        {
            PlayerPrefs.Save();
        }
    }
}
