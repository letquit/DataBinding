using System.Collections.Generic;
using Systems.Persistence;
using UnityEngine;

namespace System.Inventory
{
    public class Inventory : MonoBehaviour, IBind<InventoryData>
    {
        [SerializeField] private InventoryView view;
        [SerializeField] private int capacity = 20;
        [SerializeField] private List<ItemDetails> startingItems = new List<ItemDetails>();
        [field: SerializeField] public SerializableGuid Id { get; set; } = SerializableGuid.NewGuid();
        
        private InventoryController controller;

        private void Awake()
        {
            // controller = new InventoryController.Builder(view)
            //     .WithStartingItems(startingItems)
            //     .WithCapacity(capacity);
            //     .Build();
        }
        
        public void Bind(InventoryData data) => controller.Bind(data);
    }
}