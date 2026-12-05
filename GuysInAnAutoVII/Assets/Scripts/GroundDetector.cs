using System.Collections.Generic;
using UnityEngine;

public class GroundDetector : MonoBehaviour
{
    private readonly List<Ground> _grounds = new List<Ground>();

    public bool IsGrounded => _grounds.Count > 0;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.TryGetComponent(out Ground ground) == false)
            return;

        if (_grounds.Contains(ground))
            return;

        _grounds.Add(ground);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.TryGetComponent(out Ground ground) == false)
            return;

        _grounds.Remove(ground);
    }

    private void OnDisable()
    {
        _grounds.Clear();
    }
}