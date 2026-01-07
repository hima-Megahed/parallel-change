using System.Collections.Generic;
using System.Linq;

namespace ParallelAndNarrowChange.Field
{
    public class ShoppingCart{
        private decimal _price;
        private readonly List<int> _products = [];
        
        public decimal CalculateTotalPrice(){
            return _price;
        }
        public int CalculateProductsTotalPrice() => _products.Sum();

        public bool HasDiscount(){
            return _price > 100;
        }
        public bool HasDiscount(int productIndex){
            return _products[productIndex] > 100;
        }

        public void Add(int aPrice){
            _price = aPrice;
        }
        public void AddItem(int aPrice) => _products.Add(aPrice);

        
        public int NumberOfProducts(){
            return 1;
        }
        public int TotalNumberOfProducts => _products.Count;
    }
}
