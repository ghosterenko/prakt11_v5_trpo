namespace prakt11.Models
{
    public class MarkupCostDecorator : ICostItem
    {
        private ICostItem inner;
        private decimal percent;

        public MarkupCostDecorator(ICostItem inner, decimal percent)
        {
            this.inner = inner;
            this.percent = percent;
        }

        public string Name
        {
            get { return inner.Name + " (+" + percent + "%)"; }
        }

        public decimal Total
        {
            get { return inner.Total + inner.Total * percent / 100m; }
        }

        public override string ToString()
        {
            return $"{Name}  = {Total}";
        }
    }
}
