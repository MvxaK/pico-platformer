using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] private ItemData itemData;

    public int GetValue()
    {
        return itemData != null ? itemData.value : 1;
    }
}