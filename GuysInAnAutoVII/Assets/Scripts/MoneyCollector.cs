using System;
using UnityEngine;

public class MoneyCollector : MonoBehaviour
{
    private int _collectedCount;

    public int CollectedCount => _collectedCount;

    public event Action<int> Changed;

    public void Collect()
    {
        _collectedCount++;
        Changed?.Invoke(_collectedCount);
    }
}