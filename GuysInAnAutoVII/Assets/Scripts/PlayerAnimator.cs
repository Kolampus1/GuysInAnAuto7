using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private const float JumpHoldTime = 0.5f;
    private const string JumpAnimationName = "Guy_Jump";

    private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");
    private static readonly int IsJumpingHash = Animator.StringToHash("IsJumping");
    private static readonly int HitHash = Animator.StringToHash("Hit");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

    [SerializeField] private AudioClip _takeDamageClip;

    private Animator _animator;
    private InputReader _inputReader;
    private PlayerMover _playerMover;
    private PlayerAttack _playerAttack;
    private GroundDetector _groundDetector;
    private Health _health;
    private AudioSource _audioSource;

    private void Awake()
    {
        TryGetComponent(out _animator);
        TryGetComponent(out _inputReader);
        TryGetComponent(out _playerMover);
        TryGetComponent(out _playerAttack);
        TryGetComponent(out _groundDetector);
        TryGetComponent(out _health);
        TryGetComponent(out _audioSource);
    }

    private void OnEnable()
    {
        if (_health != null)
        {
            _health.Damaged += OnDamaged;
            _health.Died += OnDied;
        }

        if (_playerAttack != null)
            _playerAttack.AttackStarted += OnAttackStarted;
    }

    private void OnDisable()
    {
        if (_health != null)
        {
            _health.Damaged -= OnDamaged;
            _health.Died -= OnDied;
        }

        if (_playerAttack != null)
            _playerAttack.AttackStarted -= OnAttackStarted;
    }

    private void OnDamaged()
    {
        PlayHurtSound();
        if (_animator != null)
            _animator.SetTrigger(HitHash);
    }

    private void OnDied()
    {
        PlayHurtSound();
        if (_animator != null)
            _animator.SetBool(IsDeadHash, true);
    }

    private void PlayHurtSound()
    {
        if (_audioSource != null)
            _audioSource.PlayOneShot(_takeDamageClip);
        else
            AudioSource.PlayClipAtPoint(_takeDamageClip, transform.position);
    }

    private void OnAttackStarted()
    {
        if (_animator != null)
            _animator.SetTrigger(AttackHash);
    }

    private void LateUpdate()
    {
        if (_animator == null || _inputReader == null || _playerMover == null)
            return;

        if (_health != null && _health.IsAlive == false)
            return;

        bool isJumping = _playerMover.IsJumping;
        bool isAttacking = _playerAttack != null && _playerAttack.IsAttacking;
        _animator.SetBool(IsJumpingHash, isJumping);

        bool isGrounded = _groundDetector != null && _groundDetector.IsGrounded;
        bool isRunning = isJumping == false && isAttacking == false && isGrounded && Mathf.Abs(_inputReader.HorizontalInput) > 0.01f;
        _animator.SetBool(IsRunningHash, isRunning);

        if (isJumping == false)
            return;

        AnimatorStateInfo state = _animator.GetCurrentAnimatorStateInfo(0);
        if (state.IsName(JumpAnimationName) == false)
            return;
        if (state.normalizedTime < JumpHoldTime)
            return;

        _animator.Play(JumpAnimationName, 0, JumpHoldTime);
    }
}
