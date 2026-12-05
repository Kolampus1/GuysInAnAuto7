using System.Collections;
using UnityEngine;

public class HealSpawnerEffect : MonoBehaviour
{
    private Animator _animator;
    private Healer _healerPrefab;
    private Vector3 _healerSpawnPosition;
    private HealSpawner _healSpawner;
    private bool _healerSpawned;

    private void Awake()
    {
        TryGetComponent(out _animator);
    }

    public void Play(Healer healerPrefab, Vector3 healerSpawnPosition, HealSpawner healSpawner)
    {
        _healerPrefab = healerPrefab;
        _healerSpawnPosition = healerSpawnPosition;
        _healSpawner = healSpawner;
        _healerSpawned = false;
        StartCoroutine(PlaySequence());
    }

    public void SpawnHealerFromAnimation()
    {
        if (_healerSpawned)
            return;

        _healerSpawned = true;

        Healer healer = Instantiate(_healerPrefab, _healerSpawnPosition, Quaternion.identity);

        if (_healSpawner != null)
            _healSpawner.AddHealer(healer);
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
            SpawnHealerFromAnimation();
            yield return new WaitForSeconds(0.5f);
        }

        if (_healSpawner != null)
            _healSpawner.EffectFinished();

        Destroy(gameObject);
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