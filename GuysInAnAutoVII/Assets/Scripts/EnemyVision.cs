using UnityEngine;

public class EnemyVision : MonoBehaviour
{
    private static readonly Collider2D[] _seenColliders = new Collider2D[16];
    private static readonly RaycastHit2D[] _lineOfSightHits = new RaycastHit2D[16];
    private static readonly ContactFilter2D _physicsFilter = ContactFilter2D.noFilter;

    [SerializeField] private float _viewRadius = 1f;
    [SerializeField] private float _verticalTolerance = 0.35f;

    public bool TryFindPlayer(out Player player)
    {
        player = null;

        Vector2 center = transform.position;
        int count = Physics2D.OverlapCircle(center, _viewRadius, _physicsFilter, _seenColliders);
        float closestDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            Collider2D collider = _seenColliders[i];

            if (collider.TryGetComponent(out Player foundPlayer) == false)
                continue;

            if (collider.TryGetComponent(out Health health) && health.IsAlive == false)
                continue;

            if (IsOnSameLevel(collider.transform.position) == false)
                continue;

            if (HasClearLineOfSight(collider) == false)
                continue;

            float distance = Vector2.Distance(center, collider.transform.position);

            if (distance >= closestDistance)
                continue;

            closestDistance = distance;
            player = foundPlayer;
        }

        return player != null;
    }

    private bool IsOnSameLevel(Vector2 targetPosition)
    {
        float heightDifference = targetPosition.y - transform.position.y;

        if (heightDifference < -_verticalTolerance)
            return false;

        return Mathf.Abs(heightDifference) <= _verticalTolerance;
    }

    private bool HasClearLineOfSight(Collider2D targetCollider)
    {
        Vector2 origin = transform.position;
        Vector2 target = targetCollider.bounds.center;
        Vector2 offset = target - origin;
        float distance = offset.magnitude;

        if (distance <= 0.01f)
            return true;

        Vector2 direction = offset / distance;
        int hitCount = Physics2D.Raycast(origin, direction, _physicsFilter, _lineOfSightHits, distance);

        float targetHitDistance = float.MaxValue;
        float blockerDistance = float.MaxValue;

        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit2D hit = _lineOfSightHits[i];
            Collider2D hitCollider = hit.collider;

            if (hitCollider == null)
                continue;

            if (hitCollider.transform.IsChildOf(transform) || hitCollider.gameObject == gameObject)
                continue;

            if (hitCollider == targetCollider || hitCollider.transform.IsChildOf(targetCollider.transform))
            {
                if (hit.distance < targetHitDistance)
                    targetHitDistance = hit.distance;

                continue;
            }

            if (hitCollider.TryGetComponent(out Player _))
                continue;

            if (hit.distance < blockerDistance)
                blockerDistance = hit.distance;
        }

        if (targetHitDistance == float.MaxValue)
            return false;

        return targetHitDistance <= blockerDistance;
    }
}