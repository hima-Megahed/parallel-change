using System;

namespace ParallelAndNarrowChange.Field{
    public class ImagineThisIsAClientInADifferentRepository{
        public string FormattedTotalPrice(int price){
            var shoppingCart = new ShoppingCart();
            shoppingCart.AddItem(price);
            return String.Format("Total price is {0} euro", 
                shoppingCart.CalculateProductsTotalPrice());
        }
    }
}