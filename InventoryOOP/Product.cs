using System;


namespace InventoryOOP
{
    public abstract class Product
    {
        private string name;
        private decimal price;
        private int quantity;


        public string Id { get; private set; }


        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name is required.");
                name = value.Trim();
            }
        }


        public decimal Price
        {
            get { return price; }
            set
            {
                if (value <= 0) throw new ArgumentException("Price must be greater than 0.");
                price = value;
            }
        }


        public int Quantity
        {
            get { return quantity; }
            set
            {
                if (value < 0) throw new ArgumentException("Quantity cannot be negative.");
                quantity = value;
            }
        }


        protected Product(string id, string name, decimal price, int quantity)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Product ID is required.");
            Id = id.Trim().ToUpper();
            Name = name;
            Price = price;
            Quantity = quantity;
        }


        public abstract string Type { get; }


        // virtual: a child class MAY change how the selling price is calculated
        public virtual decimal FinalPrice
        {
            get { return Price; }
        }


        public virtual string Note
        {
            get { return ""; }
        }


        public decimal StockValue
        {
            get { return FinalPrice * Quantity; }
        }
    }
}
