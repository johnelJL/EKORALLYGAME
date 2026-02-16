using DrivingBatteryCharger.GameState;
using UnityEngine;

namespace DrivingBatteryCharger.Spawner
{
    public class TrafficMover : MonoBehaviour
    {
        [SerializeField] private float minSpeed = 8f;
        [SerializeField] private float maxSpeed = 20f;
        [SerializeField] private float destroyBehindDistance = 25f;

        private float speed;

        private void Start()
        {
            if (speed <= 0f)
            {
                speed = Random.Range(minSpeed, maxSpeed);
            }
        }

        public void ConfigureDifficulty(float elapsedSeconds)
        {
            var t = Mathf.Clamp01(elapsedSeconds / 180f);
            speed = Mathf.Lerp(minSpeed, maxSpeed + 12f, t);
        }

        private void Update()
        {
            if (RaceGameState.Instance == null || !RaceGameState.Instance.IsRunActive)
            {
                return;
            }

            transform.position += Vector3.back * speed * Time.deltaTime;

            var player = RaceGameState.Instance.PlayerTransform;
            if (player != null && transform.position.z < player.position.z - destroyBehindDistance)
            {
                Destroy(gameObject);
            }
        }
    }
}
