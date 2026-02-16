using DrivingBatteryCharger.GameState;
using DrivingBatteryCharger.Input;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DrivingBatteryCharger.UI
{
    public class ResultsController : MonoBehaviour
    {
        [SerializeField] private Text runDistanceText;
        [SerializeField] private Text runBatteryText;
        [SerializeField] private Text bestDistanceText;

        private void Start()
        {
            if (runDistanceText != null) runDistanceText.text = $"Distance: {SessionResultCache.Distance:0} m";
            if (runBatteryText != null) runBatteryText.text = $"Battery: {SessionResultCache.Battery:0.0}%";
            if (bestDistanceText != null) bestDistanceText.text = $"Best: {CalibrationSettings.BestDistance:0} m";
        }

        public void Retry()
        {
            SceneManager.LoadScene("Game");
        }

        public void Menu()
        {
            SceneManager.LoadScene("Menu");
        }
    }
}
