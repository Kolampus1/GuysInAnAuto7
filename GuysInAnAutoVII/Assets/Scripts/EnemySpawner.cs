using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private Transform _firstPatrolPoint;
    [SerializeField] private Transform _secondPatrolPoint;
    [SerializeField] private float _respawnDelay = 2f;

    private Enemy _spawnedEnemy;
    private Health _spawnedHealth;
    private EnemyDeathHandler _spawnedDeathHandler;
    private float _respawnTimer;

    private void Start()
    {
        SpawnEnemy();
    }

    private void Update()
    {
        if (_spawnedEnemy != null)
            return;

        if (_respawnTimer > 0f)
        {
            _respawnTimer -= Time.deltaTime;
            return;
        }

        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        _spawnedEnemy = Instantiate(_enemyPrefab, transform.position, transform.rotation);

        if (_spawnedEnemy.TryGetComponent(out EnemyMover mover))
            mover.SetPatrolPoints(_firstPatrolPoint, _secondPatrolPoint);

        if (_spawnedEnemy.TryGetComponent(out _spawnedDeathHandler))
            _spawnedDeathHandler.Finished += OnSpawnedEnemyFinished;

        if (_spawnedEnemy.TryGetComponent(out _spawnedHealth) == false)
            return;

        _spawnedHealth.Died += OnSpawnedEnemyDied;
    }

    private void OnSpawnedEnemyDied()
    {
        if (_spawnedHealth != null)
            _spawnedHealth.Died -= OnSpawnedEnemyDied;

        _spawnedHealth = null;
    }

    private void OnSpawnedEnemyFinished()
    {
        if (_spawnedDeathHandler != null)
            _spawnedDeathHandler.Finished -= OnSpawnedEnemyFinished;

        _spawnedDeathHandler = null;
        _spawnedEnemy = null;
        _respawnTimer = _respawnDelay;
    }
}