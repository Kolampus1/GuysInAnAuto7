using UnityEngine;

public class LootCharacterCollisionIgnore : MonoBehaviour
{
    private void OnEnable()
    {
        PickupPhysics2D[] loot = FindObjectsByType<PickupPhysics2D>(FindObjectsSortMode.None);
        for (int i = 0; i < loot.Length; i++)
            loot[i].IgnoreCharacter(this);
    }
}