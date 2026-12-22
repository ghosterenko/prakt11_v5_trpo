namespace prakt11.Models
{
    public class CostItem : ICostItem
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public int Price { get; set; }

        public int Total { get { return Quantity * Price; } }

        public override string ToString()
        {
            return $"{Name}  {Quantity} * {Price} = {Total}";
        }
    }
}
