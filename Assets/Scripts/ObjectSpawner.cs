using System.Runtime.CompilerServices;
using System.Threading;
using System.Timers;
using UnityEngine;
using System.Collections;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] private ObjectMove objMove;
    [SerializeField] private GameObject _prefab;
    [SerializeField] private Vector2 _spawnPlace;
    [SerializeField]  private float _minSpawnTime;
    [SerializeField]  private float _maxSpawnTime;
    [SerializeField] private int _waveForSpeedUpgrade;

    private float _randSpawnTime;
    private bool _isTimer = false;
    private float _timer = 0;

    private void Start()
    {
        _randSpawnTime = GetRandomSpawnTime();
    }

    private void Update()
    {
        if (_isTimer)
        {
            _isTimer = false;
            _timer = 0f;
            Instantiate(_prefab, _spawnPlace, Quaternion.identity);
            Debug.Log(_randSpawnTime);
            _randSpawnTime = GetRandomSpawnTime();
            _waveForSpeedUpgrade++;
        }

        if (_timer <= _randSpawnTime)
        {
            _timer += Time.deltaTime;
        }
        else
        {
            _isTimer = true;
        }

        if (_waveForSpeedUpgrade == 3)
        {
            objMove.ChangeSpeed(_prefab, _waveForSpeedUpgrade);
        }
    }

    private float GetRandomSpawnTime()
    {
        return Random.Range(_minSpawnTime, _maxSpawnTime);
    }
}
