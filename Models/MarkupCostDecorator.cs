namespace prakt11.Models
{
    public class MarkupCostDecorator : ICostItem
    {
        private ICostItem inner;
        private int percent;

        public MarkupCostDecorator(ICostItem inner, int percent)
        {
            this.inner = inner;
            this.percent = percent;
        }

        public string Name { get { return inner.Name + " (+" + percent + "%)"; } }

        public int Total { get { return (int)(inner.Total + inner.Total * percent / 100m); } }

        public override string ToString()
        {
            return $"{Name}  = {Total}";
        }
    }
}
