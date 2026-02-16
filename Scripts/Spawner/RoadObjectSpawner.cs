using System.Collections.Generic;
using DrivingBatteryCharger.GameState;
using UnityEngine;

namespace DrivingBatteryCharger.Spawner
{
    public class RoadObjectSpawner : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private List<GameObject> trafficPrefabs;
        [SerializeField] private List<GameObject> obstaclePrefabs;
        [SerializeField] private float spawnAheadDistance = 90f;
        [SerializeField] private float baseSpawnInterval = 1.2f;
        [SerializeField] private float minSpawnInterval = 0.45f;
        [SerializeField] private float difficultyRampPerMinute = 0.15f;

        private readonly float[] laneX = { -3.5f, 0f, 3.5f };
        private float spawnTimer;
        private float elapsed;

        private void Update()
        {
            if (player == null || RaceGameState.Instance == null || !RaceGameState.Instance.IsRunActive)
            {
                return;
            }

            elapsed += Time.deltaTime;
            spawnTimer += Time.deltaTime;

            float interval = Mathf.Max(minSpawnInterval, baseSpawnInterval - (elapsed / 60f) * difficultyRampPerMinute);
            if (spawnTimer < interval)
            {
                return;
            }

            spawnTimer = 0f;
            SpawnOne();
        }

        private void SpawnOne()
        {
            bool spawnTraffic = Random.value > 0.35f;
            var pool = spawnTraffic ? trafficPrefabs : obstaclePrefabs;
            if (pool == null || pool.Count == 0)
            {
                return;
            }

            int lane = Random.Range(0, laneX.Length);
            float z = player.position.z + spawnAheadDistance + Random.Range(0f, 40f);
            var prefab = pool[Random.Range(0, pool.Count)];
            var go = Instantiate(prefab, new Vector3(laneX[lane], 0f, z), Quaternion.identity);

            if (spawnTraffic && go.TryGetComponent<TrafficMover>(out var mover))
            {
                mover.ConfigureDifficulty(elapsed);
            }
        }
    }
}
