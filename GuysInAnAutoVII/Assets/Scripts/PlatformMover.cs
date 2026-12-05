using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlatformMover : MonoBehaviour
{
    [SerializeField] private Transform _upPoint;
    [SerializeField] private Transform _downPoint;
    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _waitDuration = 1f;

    private Rigidbody2D _rigidbody;
    private Transform _targetPoint;
    private float _waitTimer;

    private void Awake()
    {
        TryGetComponent(out _rigidbody);
    }

    private void Start()
    {
        if (_rigidbody == null)
            return;

        _rigidbody.position = _downPoint.position;
        _targetPoint = _upPoint;
    }

    private void FixedUpdate()
    {
        if (_targetPoint == null || _rigidbody == null)
            return;

        if (_waitTimer > 0f)
        {
            _waitTimer -= Time.fixedDeltaTime;
            return;
        }

        Vector2 current = _rigidbody.position;
        Vector2 destination = _targetPoint.position;
        Vector2 next = Vector2.MoveTowards(current, destination, _speed * Time.fixedDeltaTime);
        _rigidbody.MovePosition(next);

        if ((next - destination).sqrMagnitude < 0.0001f)
        {
            _rigidbody.MovePosition(destination);
            _waitTimer = _waitDuration;
            _targetPoint = _targetPoint == _upPoint ? _downPoint : _upPoint;
        }
    }
}