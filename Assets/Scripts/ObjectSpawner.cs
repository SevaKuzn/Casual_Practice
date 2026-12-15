using System.Runtime.CompilerServices;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _prefabSpike;
    [SerializeField] private Vector2 _spawnPlaceSpike;
    [SerializeField] private GameObject _prefabFlyEnemy;
    [SerializeField] private Vector2 _spawnPlaceFlyEnemy;
    [SerializeField]  private float _minSpawnTime;
    [SerializeField]  private float _maxSpawnTime;
    [SerializeField] private int _maxWaveCountForSpeedUpgrade;
    [SerializeField] private float _upgradeSpeed;
    [SerializeField] private float _startSpeed = 5f;

    private float _randSpawnTime;
    private int _randEnemySpawn;
    private float _timer = 0;
    private int _currentWaveCount = 0;
    private float _currentEnemySpeed;
    private void Start()
    {
        _randSpawnTime = GetRandomSpawnTime();
        _currentEnemySpeed = _startSpeed;
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= _randSpawnTime)
        {
            SpawnEnemy(Random.Range(0,2));
            _timer = 0f;
            _randSpawnTime = GetRandomSpawnTime();
            _currentWaveCount++;

            if (_currentWaveCount == _maxWaveCountForSpeedUpgrade)
            {
                _currentWaveCount = 0;
                _currentEnemySpeed += _upgradeSpeed;
            }
        }
    }

    private void SpawnEnemy(float randEnemy)
    {
        if (randEnemy == 0)
        {
            GameObject newEnemy = Instantiate(_prefabSpike, _spawnPlaceSpike, Quaternion.identity);
            ObjectMove moveScript = newEnemy.GetComponent<ObjectMove>();
            moveScript.UpgradeSpeed(_currentEnemySpeed);
        }
        if (randEnemy == 1)
        {
            GameObject newEnemy = Instantiate(_prefabFlyEnemy, _spawnPlaceFlyEnemy, Quaternion.identity);
            ObjectMove moveScript = newEnemy.GetComponent<ObjectMove>();
            moveScript.UpgradeSpeed(_currentEnemySpeed);
        }
        
    }

    private float GetRandomSpawnTime()
    {
        return Random.Range(_minSpawnTime, _maxSpawnTime);
    }
}
