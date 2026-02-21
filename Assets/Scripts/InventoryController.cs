using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace System.Inventory
{
    public class ViewModel
    {
        public readonly int Capacity;
        public readonly BindableProperty<string> Coins;

        public ViewModel(InventoryModel model, int capacity)
        {
            Capacity = capacity;
            Coins = BindableProperty<string>.Bind(() => model.Coins.ToString());
        }
    }
    
    public class InventoryController
    {
        private readonly InventoryView view;
        private readonly InventoryModel model;
        private readonly int capacity;

        private InventoryController(InventoryView view, InventoryModel model, int capacity)
        {
            Debug.Assert(view != null, "View is null");
            Debug.Assert(model != null, "Model is null");
            Debug.Assert(capacity > 0, "Capacity is less than 1");
            this.view = view;
            this.model = model;
            this.capacity = capacity;

            view.StartCoroutine(Initialize());
        }
        
        public void Bind(InventoryData data) => model.Bind(data);
        
        public void AddCoins(int amount) => model.AddCoins(amount);
        
        private IEnumerator Initialize()
        {
            yield return view.InitializeView(new ViewModel(model, capacity));
            
            model.AddCoins();

            view.OnDrop += HandleDrop;
            model.OnModelChange += HandleModelChanged;

            RefreshView();
        }

        private const string HandleDrop = "VALUE";

        private const string HandleModelChanged = "VALUE";

        private void RefreshView()
        {
            
        }

        public class Builder
        {
            public Builder(InventoryView inventoryView)
            {
                throw new NotImplementedException();
            }

            public object WithStartingItems(List<ItemDetails> startingItems)
            {
                throw new NotImplementedException();
            }
        }
    }
}