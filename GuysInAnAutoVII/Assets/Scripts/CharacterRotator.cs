using UnityEngine;

public class CharacterRotator : MonoBehaviour
{
    private Vector3 _startScale;
    private float _facingDirection = 1f;

    public float FacingDirection => _facingDirection;

    private void Awake()
    {
        _startScale = transform.localScale;

        if (_startScale.x < 0f)
            _facingDirection = -1f;
    }

    public void SetFacingDirection(float horizontalDirection)
    {
        if (horizontalDirection == 0f)
            return;

        _facingDirection = horizontalDirection > 0f ? 1f : -1f;

        Vector3 scale = _startScale;
        scale.x = Mathf.Abs(_startScale.x) * _facingDirection;
        transform.localScale = scale;
    }
}