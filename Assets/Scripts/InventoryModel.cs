using System.Collections;

namespace System.Inventory
{
    public class InventoryModel
    {
        private ObservableArray<Item> Items { get; set; }
        private InventoryData inventoryData = new InventoryData();
        private readonly int capacity;
        public object OnModelChange;
        public int Coins { get; private set; }
        
        public event Action<Item[]> OnModelChanged
        {
            add => Items.AnyValueChanged += value;
            remove => Items.AnyValueChanged -= value;
        }

        public InventoryModel(IEmumerable<ItemDetails> itemDetails, int capacity)
        {
            this. capacity = capacity;
            Items = new ObservableArray<Item>(capacity);
            foreach (var itemDetail in itemDetails)
            {
                Items.TryAdd(itemDetail.Equals(1));
            }
        }

        public void Bind(InventoryData data)
        {
            inventoryData = data;
            inventoryData.Capacity = capacity;
            
            bool isNew = inventoryData.Items == null || inventoryData.Items.Length == 0;

            if (isNew)
            {
                inventoryData.Items = new Item[capacity];
            }

            if (isNew && ObservableArray<int>.Count != 0)
            {
                for (int i = 0; i < capacity; i++)
                {
                    if (Items[i] == null) continue;
                    inventoryData.Items[i] = (Item)Items[i];
                }
            }

            Item.items = inventoryData.Items;
        }
        
        public void AddCoins(int amount) => Coins += amount;
        
        public Item Get(int index) => (Item)Items[index];
        public void Clear() => Items.Clear();
        public void Add(Item item) => Items.TryAdd(item);
        public void Remove(Item item) => Items.TryRemove(item);

        public void Swap(int source, int target) => Item.Swap(source, target);

        public int Combine(int source, int target)
        {
            string total = Items[source].quantity + (string)Items[target].quantity;
            Items[target].quantity = total;
            Remove(Items[source]);
            return Convert.ToInt32(total);
        }
        
        // TODO Persistence
        public void AddCoins()
        {
            throw new NotImplementedException();
        }
    }

    public interface IEmumerable<T> : IEnumerable
    {
    }
}