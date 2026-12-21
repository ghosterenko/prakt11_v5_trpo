using System;

namespace prakt11.Models
{
    public class EstimateFacade
    {
        public CostGroup Root { get; set; }

        public EstimateFacade()
        {
            Root = new CostGroup { Name = "Смета" };
        }

        public CostGroup AddGroup(CostGroup parent, string name)
        {
            CostGroup g = new CostGroup { Name = name };
            if (parent == null)
                parent = Root;
            parent.Items.Add(g);
            return g;
        }

        public CostItem AddItem(CostGroup parent, string name, int quantity, decimal price)
        {
            CostItem item = new CostItem { Name = name, Quantity = quantity, Price = price };
            if (parent == null)
                parent = Root;
            parent.Items.Add(item);
            return item;
        }

        public decimal GetTotal(ICostItem item, bool withMarkup, decimal percent)
        {
            if (item == null)
                return 0;

            ICostItem cost = item;
            if (withMarkup)
                cost = new MarkupCostDecorator(cost, percent);
            return cost.Total;
        }
    }
}
