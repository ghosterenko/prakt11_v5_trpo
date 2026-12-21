using System.Collections.Generic;

namespace prakt11.Models
{
    public interface ICostItem
    {
        string Name { get; }
        decimal Total { get; }
    }
}
