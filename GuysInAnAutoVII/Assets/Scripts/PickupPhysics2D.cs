using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PickupPhysics2D : MonoBehaviour
{
    [SerializeField] private float _spawnUpImpulse = 1.2f;

    private Rigidbody2D _rigidbody;
    private Collider2D _solidCollider;

    private void Awake()
    {
        TryGetComponent(out _rigidbody);

        Collider2D[] colliders = GetComponents<Collider2D>();
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].isTrigger == false)
            {
                _solidCollider = colliders[i];
                break;
            }
        }
    }

    private void OnEnable()
    {
        IgnoreAllCharacters();
        StartCoroutine(BounceOnSpawn());
    }

    public void IgnoreCharacter(Component character)
    {
        if (_solidCollider == null || character == null)
            return;

        Collider2D[] characterColliders = character.GetComponentsInChildren<Collider2D>();
        for (int i = 0; i < characterColliders.Length; i++)
        {
            if (characterColliders[i].isTrigger)
                continue;

            Physics2D.IgnoreCollision(_solidCollider, characterColliders[i], true);
        }
    }

    private void IgnoreAllCharacters()
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        for (int i = 0; i < enemies.Length; i++)
            IgnoreCharacter(enemies[i]);

        Player[] players = FindObjectsByType<Player>(FindObjectsSortMode.None);
        for (int i = 0; i < players.Length; i++)
            IgnoreCharacter(players[i]);
    }

    private IEnumerator BounceOnSpawn()
    {
        if (_rigidbody == null)
            yield break;

        _rigidbody.WakeUp();
        _rigidbody.bodyType = RigidbodyType2D.Dynamic;
        _rigidbody.linearVelocity = Vector2.zero;
        yield return new WaitForFixedUpdate();
        _rigidbody.AddForce(Vector2.up * _spawnUpImpulse, ForceMode2D.Impulse);
    }
}