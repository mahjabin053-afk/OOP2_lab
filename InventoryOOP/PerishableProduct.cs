using System;


namespace InventoryOOP
{
    public class PerishableProduct : Product
    {
        public DateTime ExpiryDate { get; set; }


        public PerishableProduct(string id, string name, decimal price, int quantity, DateTime expiry)
            : base(id, name, price, quantity)
        {
            ExpiryDate = expiry.Date;
        }


        public override string Type { get { return "Perishable"; } }


        private int DaysLeft
        {
            get { return (ExpiryDate - DateTime.Today).Days; }
        }


        // 20% discount when 3 days or less are left; free (0) once expired
        public override decimal FinalPrice
        {
            get
            {
                if (DaysLeft < 0) return 0;
                if (DaysLeft <= 3) return Math.Round(Price * 0.8m, 2);
                return Price;
            }
        }


        public override string Note
        {
            get
            {
                if (DaysLeft < 0) return "EXPIRED";
                if (DaysLeft <= 3) return "20% off - expires in " + DaysLeft + " day(s)";
                return "Expires " + ExpiryDate.ToString("dd-MMM-yyyy");
            }
        }
    }
}
