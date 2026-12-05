using System;
using UnityEngine;

[DefaultExecutionOrder(-50)]
public class PlayerAttack : MonoBehaviour
{
    private static readonly Collider2D[] _hitColliders = new Collider2D[16];
    private static readonly ContactFilter2D _hitFilter = ContactFilter2D.noFilter;

    [SerializeField] private float _attackRadius = 1f;
    [SerializeField] private int _damage = 1;
    [SerializeField] private float _attackCooldown = 0.5f;
    [SerializeField] private AudioClip _hitEnemyClip;

    private InputReader _inputReader;
    private PlayerMover _playerMover;
    private CharacterRotator _characterRotator;
    private Health _health;
    private AudioSource _audioSource;

    private float _cooldownTimer;
    private bool _damageFromAnimation;

    public bool IsAttacking => _cooldownTimer > 0f;

    public event Action AttackStarted;

    private void Awake()
    {
        TryGetComponent(out _inputReader);
        TryGetComponent(out _playerMover);
        TryGetComponent(out _characterRotator);
        TryGetComponent(out _health);
        TryGetComponent(out _audioSource);
    }

    private void Update()
    {
        if (_cooldownTimer > 0f)
            _cooldownTimer -= Time.deltaTime;

        if (_inputReader == null || _health == null || _health.IsAlive == false)
            return;

        if (_inputReader.ConsumeAttackPress() == false)
            return;

        if (_playerMover != null && _playerMover.IsJumping)
            return;

        if (IsAttacking)
            return;

        _cooldownTimer = _attackCooldown;
        _damageFromAnimation = true;
        AttackStarted?.Invoke();
    }

    public void ApplyDamage()
    {
        if (_damageFromAnimation == false)
            return;

        if (_health != null && _health.IsAlive == false)
            return;

        _damageFromAnimation = false;
        DoHit();
    }

    private void DoHit()
    {
        if (_characterRotator == null)
            return;

        Vector2 position = transform.position;
        int count = Physics2D.OverlapCircle(position, _attackRadius, _hitFilter, _hitColliders);
        float facingDirection = _characterRotator.FacingDirection;
        bool hitEnemy = false;

        for (int i = 0; i < count; i++)
        {
            Collider2D collider = _hitColliders[i];

            if (collider.TryGetComponent(out Health health) == false)
                continue;
            if (health == _health)
                continue;
            if (collider.TryGetComponent(out Player _))
                continue;
            if (health.IsAlive == false)
                continue;

            Vector2 delta = (Vector2)collider.transform.position - position;
            if (delta.x * facingDirection <= 0f)
                continue;

            bool isEnemy = collider.TryGetComponent(out Enemy _);
            health.TakeDamage(_damage);
            if (isEnemy)
                hitEnemy = true;
        }

        if (hitEnemy)
            PlayHitSound();
    }

    private void PlayHitSound()
    {
        if (_audioSource != null)
            _audioSource.PlayOneShot(_hitEnemyClip);
        else
            AudioSource.PlayClipAtPoint(_hitEnemyClip, transform.position);
    }
}
