using System;
using UnityEngine;

[RequireComponent(typeof(PickupPhysics2D))]
public class Healer : MonoBehaviour
{
    [SerializeField] private int _healAmount = 1;
    [SerializeField] private AudioClip _collectClip;

    public event Action Collected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player _) == false)
            return;

        if (collision.TryGetComponent(out Health health) == false)
            return;

        if (health.Heal(_healAmount) == false)
            return;

        Collected?.Invoke();
        AudioSource.PlayClipAtPoint(_collectClip, transform.position);
        Destroy(gameObject);
    }
}