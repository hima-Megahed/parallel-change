using System.Collections;
using System.Collections.Generic;

namespace ParallelAndNarrowChange.Field
{
    public class ShoppingCart{
        private decimal _price;
        private IList _products = new List<int>();
        
        public decimal CalculateTotalPrice(){
            return _price;
        }

        public bool HasDiscount(){
            return _price > 100;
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
