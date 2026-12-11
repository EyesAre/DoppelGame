using UnityEngine;
using System;

public enum CollectibleType 
    {
        key,
        coin,
        healthPickup
    }
public class ItemCollectScript : MonoBehaviour, ICollectibles
{
    public static event Action<int, CollectibleType> OnItemCollected;
    public int IncrementValue = 1;
    public CollectibleType ItemType;
    public GameObject destroy;

    public void CollectItem()
    {
        Destroy(destroy);
        OnItemCollected?.Invoke(IncrementValue, ItemType);
    }
}

