using UnityEngine.SceneManagement;

namespace DrivingBatteryCharger.UI
{
    public class MenuController : UnityEngine.MonoBehaviour
    {
        public void OpenCalibration()
        {
            SceneManager.LoadScene("Calibration");
        }

        public void QuickStart()
        {
            SceneManager.LoadScene("Game");
        }

        public void Quit()
        {
            UnityEngine.Application.Quit();
        }
    }
}
