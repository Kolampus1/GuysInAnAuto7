using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _patrolSpeed = 1f;
    [SerializeField] private float _chaseSpeed = 2f;
    [SerializeField] private float _arrivalDistance = 0.1f;
    [SerializeField] private float _pauseDuration = 2f;

    public float PatrolSpeed => _patrolSpeed;
    public float ChaseSpeed => _chaseSpeed;
    public float ArrivalDistance => _arrivalDistance;
    public float PauseDuration => _pauseDuration;
}