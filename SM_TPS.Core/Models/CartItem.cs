namespace SM_TPS.Core.Models
{
    /// <summary>
    /// Represents a single line item in the sales cart.
    /// Subtotal is a read-only computed property; it is always Product.Price * Quantity.
    /// </summary>
    public class CartItem : ValidatableModelBase
    {
        private Product _product = null!;
        private int _quantity;

        public Product Product
        {
            get => _product;
            set => SetProperty(ref _product, value);
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                if (SetProperty(ref _quantity, value))
                {
                    ValidateQuantity();
                    OnPropertyChanged(nameof(LineTotal));
                }
            }
        }

        /// <summary>Computed: Price × Quantity. Updates automatically when either changes.</summary>
        public decimal LineTotal => Product?.Price * Quantity ?? 0m;

        private void ValidateQuantity()
        {
            ClearErrors(nameof(Quantity));
            if (_quantity <= 0)
                AddError("Quantity must be at least 1.", nameof(Quantity));
            if (Product != null && _quantity > Product.StockQuantity)
                AddError($"Insufficient stock. Only {Product.StockQuantity} available.", nameof(Quantity));
        }
    }
}
