namespace ParallelAndNarrowChange.Field
{
    public class ShoppingCart{
        private decimal _price;

        public decimal CalculateTotalPrice(){
            return _price;
        }

        public bool HasDiscount(){
            return _price > 100;
        }

        public void Add(int aPrice){
            _price = aPrice;
        }

        public int NumberOfProducts(){
            return 1;
        }
    }
}
