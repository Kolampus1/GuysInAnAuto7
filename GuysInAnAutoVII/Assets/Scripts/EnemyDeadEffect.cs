using System;
using System.Collections;
using UnityEngine;

public class EnemyDeadEffect : MonoBehaviour
{
    private Animator _animator;
    private Money _moneyPrefab;
    private Vector3 _moneySpawnPosition;
    private Action<Vector3> _onMoneySpawned;
    private bool _moneySpawned;

    private void Awake()
    {
        TryGetComponent(out _animator);
    }

    public void Play(Money moneyPrefab, Vector3 moneySpawnPosition, Action<Vector3> onMoneySpawned = null)
    {
        _moneyPrefab = moneyPrefab;
        _moneySpawnPosition = moneySpawnPosition;
        _onMoneySpawned = onMoneySpawned;
        _moneySpawned = false;
        StartCoroutine(PlaySequence());
    }

    public void SpawnMoneyFromAnimation()
    {
        if (_moneySpawned)
            return;

        _moneySpawned = true;
        SpawnMoney();
    }

    private IEnumerator PlaySequence()
    {
        yield return null;

        float clipLength = GetClipLength();
        if (clipLength > 0f)
        {
            yield return new WaitForSeconds(clipLength);
        }
        else
        {
            SpawnMoneyFromAnimation();
            yield return new WaitForSeconds(0.5f);
        }

        Destroy(gameObject);
    }

    private void SpawnMoney()
    {
        Instantiate(_moneyPrefab, _moneySpawnPosition, Quaternion.identity);
        _onMoneySpawned?.Invoke(_moneySpawnPosition);
    }

    private float GetClipLength()
    {
        if (_animator == null)
            return 0f;

        AnimatorStateInfo state = _animator.GetCurrentAnimatorStateInfo(0);
        if (state.length > 0f)
            return state.length;

        AnimatorClipInfo[] clips = _animator.GetCurrentAnimatorClipInfo(0);
        if (clips.Length > 0 && clips[0].clip != null)
            return clips[0].clip.length;

        return 0f;
    }
}