namespace prakt11.Models
{
    public class CostItem : ICostItem
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public decimal Total
        {
            get { return Quantity * Price; }
        }

        public override string ToString()
        {
            return $"{Name}  {Quantity} * {Price} = {Total}";
        }
    }
}
