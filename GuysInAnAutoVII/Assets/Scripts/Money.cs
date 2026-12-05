using UnityEngine;

[RequireComponent(typeof(PickupPhysics2D))]
public class Money : MonoBehaviour
{
    [SerializeField] private AudioClip _collectClip;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player _) == false)
            return;

        if (collision.TryGetComponent(out MoneyCollector moneyCollector) == false)
            return;

        moneyCollector.Collect();
        AudioSource.PlayClipAtPoint(_collectClip, transform.position);
        Destroy(gameObject);
    }
}