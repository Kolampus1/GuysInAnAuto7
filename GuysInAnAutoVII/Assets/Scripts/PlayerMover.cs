using UnityEngine;

public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 2f;
    [SerializeField] private float _jumpForce = 5f;

    private InputReader _inputReader;
    private GroundDetector _groundDetector;
    private CharacterRotator _characterRotator;
    private PlayerAttack _playerAttack;
    private Health _health;
    private Rigidbody2D _rigidbody;

    private bool _needJump;
    private bool _isJumping;
    private bool _wasInAir;

    public bool IsJumping => _isJumping;

    private void Awake()
    {
        TryGetComponent(out _inputReader);
        TryGetComponent(out _groundDetector);
        TryGetComponent(out _characterRotator);
        TryGetComponent(out _playerAttack);
        TryGetComponent(out _health);
        TryGetComponent(out _rigidbody);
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

    private void Update()
    {
        if (_inputReader == null || _groundDetector == null || _characterRotator == null)
            return;

        if (_health != null && _health.IsAlive == false)
            return;

        _characterRotator.SetFacingDirection(_inputReader.HorizontalInput);

        if (_playerAttack != null && _playerAttack.IsAttacking)
            _needJump = false;

        bool jumpPressed = _inputReader.ConsumeJumpPress();

        if (jumpPressed && (_isJumping || (_playerAttack != null && _playerAttack.IsAttacking)))
            return;

        if (jumpPressed && _isJumping == false && _groundDetector.IsGrounded)
        {
            _isJumping = true;
            _needJump = true;
            _wasInAir = false;
        }

        if (_isJumping && _groundDetector.IsGrounded == false)
            _wasInAir = true;

        if (_isJumping && _wasInAir && _groundDetector.IsGrounded)
        {
            _isJumping = false;
            _wasInAir = false;
        }
    }

    private void FixedUpdate()
    {
        if (_inputReader == null || _rigidbody == null)
            return;

        if (_health != null && _health.IsAlive == false)
            return;

        Vector2 velocity = _rigidbody.linearVelocity;
        velocity.x = _inputReader.HorizontalInput * _moveSpeed;
        _rigidbody.linearVelocity = velocity;

        if (_needJump == false || _groundDetector == null)
            return;

        if (_playerAttack != null && _playerAttack.IsAttacking)
        {
            _needJump = false;
            return;
        }

        if (_groundDetector.IsGrounded)
            _rigidbody.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);

        _needJump = false;
    }

    private void OnDied()
    {
        if (_rigidbody == null)
            return;

        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.bodyType = RigidbodyType2D.Kinematic;
    }
}