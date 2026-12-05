using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");
    private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int HitHash = Animator.StringToHash("Hit");
    private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

    private Animator _animator;
    private EnemyMover _enemyMover;
    private EnemyAttack _enemyAttack;
    private Health _health;

    private void Awake()
    {
        TryGetComponent(out _animator);
        TryGetComponent(out _enemyMover);
        TryGetComponent(out _enemyAttack);
        TryGetComponent(out _health);
    }

    private void OnEnable()
    {
        if (_health != null)
        {
            _health.Damaged += OnDamaged;
            _health.Died += OnDied;
        }

        if (_enemyAttack != null)
            _enemyAttack.AttackStarted += OnAttackStarted;
    }

    private void OnDisable()
    {
        if (_health != null)
        {
            _health.Damaged -= OnDamaged;
            _health.Died -= OnDied;
        }

        if (_enemyAttack != null)
            _enemyAttack.AttackStarted -= OnAttackStarted;
    }

    private void OnDamaged()
    {
        if (_animator == null)
            return;

        _animator.SetTrigger(HitHash);
    }

    private void OnDied()
    {
        if (_animator == null)
            return;

        _animator.SetBool(IsWalkingHash, false);
        _animator.SetBool(IsRunningHash, false);
        _animator.SetBool(IsDeadHash, true);
    }

    private void OnAttackStarted()
    {
        if (_animator == null)
            return;

        _animator.SetTrigger(AttackHash);
    }

    public void BeginAttack()
    {
        if (_enemyAttack == null)
            TryGetComponent(out _enemyAttack);

        if (_enemyAttack == null)
            return;

        _enemyAttack.NotifyBeginAttack();
    }

    public void ApplyDamage()
    {
        if (_enemyAttack == null)
            TryGetComponent(out _enemyAttack);

        if (_enemyAttack == null)
            return;

        _enemyAttack.NotifyApplyDamage();
    }

    public void EndAttack()
    {
        if (_enemyAttack == null)
            TryGetComponent(out _enemyAttack);

        if (_enemyAttack == null)
            return;

        _enemyAttack.NotifyEndAttack();
    }

    private void LateUpdate()
    {
        if (_animator == null || _enemyMover == null)
            return;

        if (_health != null && _health.IsAlive == false)
            return;

        if (_enemyAttack != null && _enemyAttack.IsAttacking)
        {
            _animator.SetBool(IsWalkingHash, false);
            _animator.SetBool(IsRunningHash, false);
            return;
        }

        bool isWalking = _enemyMover.IsWalking;
        bool isRunning = _enemyMover.IsRunning;

        if (_enemyAttack != null && _enemyAttack.IsMovementBlocked)
        {
            isWalking = false;
            isRunning = false;
        }

        _animator.SetBool(IsWalkingHash, isWalking);
        _animator.SetBool(IsRunningHash, isRunning);
    }
}