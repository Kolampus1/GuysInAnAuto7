using System;
using System.Collections;
using UnityEngine;

public class EnemyDeathHandler : MonoBehaviour
{
    [SerializeField] private float _lieStillDuration = 2f;
    [SerializeField] private EnemyDeadEffect _enemyDeadEffectPrefab;
    [SerializeField] private Money _moneyPrefab;
    [SerializeField] private AudioClip _moneySpawnClip;

    private Health _health;
    private Collider2D[] _colliders;
    private bool _isDead;
    private bool _isRemoving;

    public event Action Finished;

    private void Awake()
    {
        TryGetComponent(out _health);
        _colliders = GetComponentsInChildren<Collider2D>();
    }

    private void OnEnable()
    {
        if (_health != null)
            _health.Died += OnDied;
    }

    private void OnDisable()
    {
        if (_health != null)
            _health.Died -= OnDied;
    }

    private void OnDied()
    {
        if (_isDead)
            return;

        _isDead = true;
        for (int i = 0; i < _colliders.Length; i++)
            _colliders[i].enabled = false;
    }

    public void OnDeathAnimationFinished()
    {
        if (_isRemoving)
            return;

        _isRemoving = true;
        StartCoroutine(RemoveAfterWait());
    }

    private IEnumerator RemoveAfterWait()
    {
        yield return new WaitForSeconds(_lieStillDuration);

        Vector3 position = transform.position;

        EnemyDeadEffect effect = Instantiate(_enemyDeadEffectPrefab, position, Quaternion.identity);
        effect.Play(_moneyPrefab, position, PlayMoneySound);

        Finished?.Invoke();
        Destroy(gameObject);
    }

    private void PlayMoneySound(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(_moneySpawnClip, position);
    }
}