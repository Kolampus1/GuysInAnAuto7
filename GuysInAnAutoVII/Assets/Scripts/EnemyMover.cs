using UnityEngine;

[DefaultExecutionOrder(10)]
public class EnemyMover : MonoBehaviour
{
    private Enemy _enemy;
    private CharacterRotator _characterRotator;
    private EnemyVision _enemyVision;
    private EnemyAttack _enemyAttack;
    private EnemyGroundDetector _groundDetector;
    private Rigidbody2D _rigidbody;
    private Health _health;

    private Transform _firstPatrolPoint;
    private Transform _secondPatrolPoint;
    private Transform _patrolTargetPoint;

    private float _pauseTimer;
    private bool _isFrozen;
    private float _moveDirection;
    private float _moveSpeed;

    public bool IsWalking { get; private set; }
    public bool IsRunning { get; private set; }

    private void Awake()
    {
        TryGetComponent(out _enemy);
        TryGetComponent(out _characterRotator);
        TryGetComponent(out _enemyVision);
        TryGetComponent(out _enemyAttack);
        TryGetComponent(out _groundDetector);
        TryGetComponent(out _rigidbody);
        TryGetComponent(out _health);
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

    public void SetPatrolPoints(Transform firstPoint, Transform secondPoint)
    {
        _firstPatrolPoint = firstPoint;
        _secondPatrolPoint = secondPoint;
        _patrolTargetPoint = _secondPatrolPoint;
        _pauseTimer = 0f;
    }

    private void Update()
    {
        IsWalking = false;
        IsRunning = false;
        _moveDirection = 0f;
        _moveSpeed = 0f;

        if (_isFrozen || _enemy == null)
            return;

        if (_health != null && _health.IsAlive == false)
            return;

        if (_enemyAttack != null && _enemyAttack.IsMovementBlocked)
            return;

        if (_groundDetector != null && _groundDetector.IsGroundBelow() == false)
            return;

        if (_pauseTimer > 0f)
        {
            _pauseTimer -= Time.deltaTime;
            return;
        }

        if (_enemyVision != null && _enemyVision.TryFindPlayer(out Player player))
        {
            UpdateChase(player.transform);
            return;
        }

        UpdatePatrol();
    }

    private void UpdateChase(Transform playerTransform)
    {
        float attackRange = _enemyAttack != null ? _enemyAttack.AttackRange : 0f;
        float distance = Vector2.Distance(transform.position, playerTransform.position);

        if (distance <= attackRange)
            return;

        IsRunning = true;

        float direction = Mathf.Sign(playerTransform.position.x - transform.position.x);

        if (_characterRotator != null)
            _characterRotator.SetFacingDirection(direction);

        if (CanStepForward(direction) == false)
        {
            ArriveAtNearestPatrolPoint();
            return;
        }

        _moveDirection = direction;
        _moveSpeed = _enemy.ChaseSpeed;
    }

    private void UpdatePatrol()
    {
        if (_patrolTargetPoint == null)
            return;

        float distance = Vector2.Distance(transform.position, _patrolTargetPoint.position);

        if (distance <= _enemy.ArrivalDistance)
        {
            _pauseTimer = _enemy.PauseDuration;
            _patrolTargetPoint = _patrolTargetPoint == _firstPatrolPoint ? _secondPatrolPoint : _firstPatrolPoint;
            return;
        }

        float direction = Mathf.Sign(_patrolTargetPoint.position.x - transform.position.x);

        if (CanStepForward(direction) == false)
        {
            _pauseTimer = _enemy.PauseDuration;
            _patrolTargetPoint = _patrolTargetPoint == _firstPatrolPoint ? _secondPatrolPoint : _firstPatrolPoint;
            return;
        }

        _moveDirection = direction;

        if (_characterRotator != null)
            _characterRotator.SetFacingDirection(_moveDirection);

        _moveSpeed = _enemy.PatrolSpeed;
        IsWalking = true;
    }

    private void ArriveAtNearestPatrolPoint()
    {
        if (_firstPatrolPoint == null || _secondPatrolPoint == null)
            return;

        float distanceToFirst = Vector2.Distance(transform.position, _firstPatrolPoint.position);
        float distanceToSecond = Vector2.Distance(transform.position, _secondPatrolPoint.position);

        Transform nearerPoint = distanceToFirst <= distanceToSecond ? _firstPatrolPoint : _secondPatrolPoint;
        Transform fartherPoint = nearerPoint == _firstPatrolPoint ? _secondPatrolPoint : _firstPatrolPoint;

        _patrolTargetPoint = fartherPoint;
        _pauseTimer = _enemy.PauseDuration;
    }

    private bool CanStepForward(float direction)
    {
        if (direction == 0f)
            return false;

        if (_groundDetector == null)
            return true;

        if (_groundDetector.IsGroundBelow() == false)
            return false;

        return _groundDetector.IsGroundAhead(direction);
    }

    private void FixedUpdate()
    {
        if (_rigidbody == null)
            return;

        if (_enemyAttack != null && _enemyAttack.IsMovementBlocked)
        {
            Vector2 blockedVelocity = _rigidbody.linearVelocity;
            blockedVelocity.x = 0f;
            _rigidbody.linearVelocity = blockedVelocity;
            return;
        }

        if (_isFrozen || _moveSpeed == 0f || _moveDirection == 0f || CanStepForward(_moveDirection) == false)
        {
            Vector2 velocity = _rigidbody.linearVelocity;
            velocity.x = 0f;
            _rigidbody.linearVelocity = velocity;
            return;
        }

        Vector2 moveVelocity = _rigidbody.linearVelocity;
        moveVelocity.x = _moveDirection * _moveSpeed;
        _rigidbody.linearVelocity = moveVelocity;
    }

    private void OnDied()
    {
        _isFrozen = true;
        IsWalking = false;
        IsRunning = false;

        if (_rigidbody == null)
            return;

        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.bodyType = RigidbodyType2D.Kinematic;
    }
}