using UnityEngine;

public class HealSpawner : MonoBehaviour
{
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private Healer _healerPrefab;
    [SerializeField] private HealSpawnerEffect _effectPrefab;
    [SerializeField] private float _respawnDelay = 15f;
    [SerializeField] private AudioClip _healerSpawnClip;

    private Healer _healer;
    private bool _effectPlaying;
    private float _respawnTimer;
    private int _lastPointIndex = -1;

    private void Start()
    {
        TrySpawn();
    }

    private void Update()
    {
        if (_healer != null || _effectPlaying)
            return;

        if (_respawnTimer > 0f)
        {
            _respawnTimer -= Time.deltaTime;
            return;
        }

        TrySpawn();
    }

    public void AddHealer(Healer healer)
    {
        if (healer == null)
            return;

        AudioSource.PlayClipAtPoint(_healerSpawnClip, healer.transform.position);

        _healer = healer;
        healer.Collected += OnHealerTaken;
    }

    public void EffectFinished()
    {
        _effectPlaying = false;
    }

    private void OnHealerTaken()
    {
        if (_healer != null)
            _healer.Collected -= OnHealerTaken;

        _healer = null;
        _respawnTimer = _respawnDelay;
    }

    private void TrySpawn()
    {
        Transform point = GetSpawnPoint();
        Vector3 position = point.position;
        _effectPlaying = true;

        HealSpawnerEffect effect = Instantiate(_effectPrefab, position, Quaternion.identity);
        effect.Play(_healerPrefab, position, this);
    }

    private Transform GetSpawnPoint()
    {
        if (_spawnPoints.Length == 1)
            return _spawnPoints[0];

        int index = Random.Range(0, _spawnPoints.Length);
        while (index == _lastPointIndex)
            index = Random.Range(0, _spawnPoints.Length);

        _lastPointIndex = index;
        return _spawnPoints[index];
    }
}