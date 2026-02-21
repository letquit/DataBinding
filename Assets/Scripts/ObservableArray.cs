namespace System.Inventory
{
    public class ObservableArray<T>
    {
        public const int Count = 0;

        public ObservableArray(int capacity)
        {
            throw new NotImplementedException();
        }

        public event Action<Item[]> AnyValueChanged;

        public void TryAdd(object create)
        {
            throw new NotImplementedException();
        }

        public Item this[int i]
        {
            get => throw new NotImplementedException();
        }

        public void Clear()
        {
            throw new NotImplementedException();
        }

        public void TryRemove(Item item)
        {
            throw new NotImplementedException();
        }
    }
}