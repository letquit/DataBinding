namespace System.Inventory
{
    public class Item
    {
        public static Item[] items { get; set; }
        public object quantity { get; set; }

        public static void Swap(int source, int target)
        {
            throw new NotImplementedException();
        }
    }
}