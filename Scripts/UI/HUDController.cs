using DrivingBatteryCharger.GameState;
using UnityEngine;
using UnityEngine.UI;

namespace DrivingBatteryCharger.UI
{
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private Slider batteryBar;
        [SerializeField] private Text batteryText;
        [SerializeField] private Text distanceText;
        [SerializeField] private Text speedText;
        [SerializeField] private Text integrityText;

        private void Update()
        {
            var state = RaceGameState.Instance;
            if (state == null)
            {
                return;
            }

            if (batteryBar != null) batteryBar.value = state.BatteryPercent / 100f;
            if (batteryText != null) batteryText.text = $"{state.BatteryPercent:0.0}%";
            if (distanceText != null) distanceText.text = $"{state.Distance:0} m";
            if (speedText != null) speedText.text = $"{state.Speed:0.0} m/s";
            if (integrityText != null) integrityText.text = new string('♥', Mathf.Max(0, state.Integrity));
        }
    }
}
