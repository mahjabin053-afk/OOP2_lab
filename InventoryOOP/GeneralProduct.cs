namespace InventoryOOP
{
    // No overrides except Type: a general product sells at its normal Price
    public class GeneralProduct : Product
    {
        public GeneralProduct(string id, string name, decimal price, int quantity)
            : base(id, name, price, quantity)
        {
        }

        public override string Type { get { return "General"; } }
    }
}
