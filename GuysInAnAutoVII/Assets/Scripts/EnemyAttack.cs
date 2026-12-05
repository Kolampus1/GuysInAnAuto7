using System;
using UnityEngine;

[DefaultExecutionOrder(-50)]
public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private float _attackRange = 1f;
    [SerializeField] private int _damage = 1;
    [SerializeField] private float _attackInterval = 1f;

    private EnemyVision _enemyVision;
    private CharacterRotator _characterRotator;
    private Rigidbody2D _rigidbody;
    private Health _health;

    private float _attackCooldown;
    private bool _attackPending;
    private bool _isAttacking;
    private bool _waitingForDamageEvent;

    public bool IsAttacking => _isAttacking;
    public bool IsMovementBlocked => _isAttacking || _attackPending;
    public float AttackRange => _attackRange;

    public event Action AttackStarted;

    private void Awake()
    {
        TryGetComponent(out _enemyVision);
        TryGetComponent(out _characterRotator);
        TryGetComponent(out _rigidbody);
        TryGetComponent(out _health);
    }

    private void Update()
    {
        if (_attackCooldown > 0f)
            _attackCooldown -= Time.deltaTime;

        if (_health != null && _health.IsAlive == false)
            return;

        if (_isAttacking || _attackPending)
            return;

        if (_enemyVision == null || _enemyVision.TryFindPlayer(out Player player) == false)
            return;

        if (player.TryGetComponent(out Health playerHealth) == false || playerHealth.IsAlive == false)
            return;

        if (IsPlayerInAttackRange(player) == false)
            return;

        if (_attackCooldown > 0f)
            return;

        float direction = Mathf.Sign(player.transform.position.x - transform.position.x);

        if (_characterRotator != null)
            _characterRotator.SetFacingDirection(direction);

        RequestAttack();
    }

    private void RequestAttack()
    {
        _attackPending = true;
        _waitingForDamageEvent = true;
        AttackStarted?.Invoke();
    }

    public void NotifyBeginAttack()
    {
        _attackPending = false;
        _isAttacking = true;

        if (_rigidbody == null)
            return;

        Vector2 velocity = _rigidbody.linearVelocity;
        velocity.x = 0f;
        _rigidbody.linearVelocity = velocity;
    }

    public void NotifyApplyDamage()
    {
        if (_isAttacking == false || _waitingForDamageEvent == false)
            return;

        _waitingForDamageEvent = false;

        if (_enemyVision == null || _enemyVision.TryFindPlayer(out Player player) == false)
            return;

        if (player.TryGetComponent(out Health playerHealth) == false || playerHealth.IsAlive == false)
            return;

        if (IsPlayerInAttackRange(player) == false)
            return;

        playerHealth.TakeDamage(_damage);
    }

    public void NotifyEndAttack()
    {
        _isAttacking = false;
        _attackPending = false;
        _waitingForDamageEvent = false;
        _attackCooldown = _attackInterval;

        if (_rigidbody == null)
            return;

        Vector2 velocity = _rigidbody.linearVelocity;
        velocity.x = 0f;
        _rigidbody.linearVelocity = velocity;
    }

    private bool IsPlayerInAttackRange(Player player)
    {
        float distance = Vector2.Distance(transform.position, player.transform.position);
        return distance <= _attackRange;
    }
}