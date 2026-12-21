using System.Collections.Generic;

namespace prakt11.Models
{
    public class CostGroup : ICostItem
    {
        public string Name { get; set; }
        public List<ICostItem> Items { get; set; } = new List<ICostItem>();

        public decimal Total
        {
            get
            {
                decimal sum = 0;
                foreach (ICostItem item in Items)
                    sum += item.Total;
                return sum;
            }
        }

        public override string ToString()
        {
            return $"{Name}  = {Total}";
        }
    }
}
