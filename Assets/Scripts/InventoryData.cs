using Systems.Persistence;
using UnityEngine;

namespace System.Inventory
{
    [Serializable]
    public class InventoryData : ISaveable
    {
        [field: SerializeField] public SerializableGuid Id { get; init; }
        public Item[] Items;
        public int Capacity;
        public int Count;
    }
}