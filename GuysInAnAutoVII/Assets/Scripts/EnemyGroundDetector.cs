using UnityEngine;

public class EnemyGroundDetector : MonoBehaviour
{
    [SerializeField] private Transform _groundCheckPoint;
    [SerializeField] private float _forwardCheckDistance = 0.5f;
    [SerializeField] private float _rayDistance = 0.5f;

    public bool IsGroundBelow()
    {
        Vector2 origin = _groundCheckPoint.position;
        return HasGroundRaycast(origin, Vector2.down);
    }

    public bool IsGroundAhead(float facingDirection)
    {
        if (facingDirection == 0f)
            return true;

        Vector2 origin = (Vector2)_groundCheckPoint.position + Vector2.right * facingDirection * _forwardCheckDistance;
        return HasGroundRaycast(origin, Vector2.down);
    }

    private bool HasGroundRaycast(Vector2 origin, Vector2 direction)
    {
        RaycastHit2D[] raycastHits = Physics2D.RaycastAll(origin, direction, _rayDistance);

        for (int i = 0; i < raycastHits.Length; i++)
        {
            Collider2D collider = raycastHits[i].collider;

            if (collider == null)
                continue;

            if (collider.transform.IsChildOf(transform) || collider.gameObject == gameObject)
                continue;

            if (collider.TryGetComponent(out Ground _))
                return true;
        }

        return false;
    }
}