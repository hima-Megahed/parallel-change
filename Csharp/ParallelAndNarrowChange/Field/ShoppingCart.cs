using System.Collections.Generic;
using System.Linq;

namespace ParallelAndNarrowChange.Field
{
    public class ShoppingCart{
        private readonly List<int> _products = [];
        
        public int CalculateProductsTotalPrice() => _products.Sum();
        
        public bool HasAnyDiscount() => _products.Any(p => p > 100);
        
        public void AddItem(int aPrice) => _products.Add(aPrice);
        
        public int TotalNumberOfProducts => _products.Count;
    }
}
