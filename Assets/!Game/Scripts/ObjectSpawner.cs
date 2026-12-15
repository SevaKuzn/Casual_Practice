using System.Runtime.CompilerServices;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private Vector2 _spawnPlace;
    [SerializeField]  private float _minSpawnTime;
    [SerializeField]  private float _maxSpawnTime;
    [SerializeField] private int _maxWaveCountForSpeedUpgrade;
    [SerializeField] private float _upgradeSpeed;
    [SerializeField] private float _startSpeed = 5f;
    [SerializeField] private float _maxEnemySpeed = 30f;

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
            _timer = 0f;
            _randSpawnTime = GetRandomSpawnTime();
            _currentWaveCount++;
            SpawnEnemy();

            if (_currentWaveCount == _maxWaveCountForSpeedUpgrade)
            {
                _currentWaveCount = 0;
                if (_currentEnemySpeed < _maxEnemySpeed)
                {
                    _currentEnemySpeed += _upgradeSpeed;
                }
            }
        }
    }

    private void SpawnEnemy()
    {
            GameObject newEnemy = Instantiate(_prefab, _spawnPlace, Quaternion.identity);
            ObjectMove moveScript = newEnemy.GetComponent<ObjectMove>();
            moveScript.UpgradeSpeed(_currentEnemySpeed);
    }

    private float GetRandomSpawnTime()
    {
        return Random.Range(_minSpawnTime, _maxSpawnTime);
    }
}
