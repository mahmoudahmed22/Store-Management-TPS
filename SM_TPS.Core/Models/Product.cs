using System;

namespace SM_TPS.Core.Models
{
    /// <summary>
    /// Represents a product in the inventory.
    /// Inherits ValidatableModelBase to support two-way data binding and UI validation.
    /// </summary>
    public class Product : ValidatableModelBase
    {
        private Guid _id;
        private string _sku = string.Empty;
        private string _name = string.Empty;
        private decimal _price;
        private int _stockQuantity;

        public Guid Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string SKU
        {
            get => _sku;
            set
            {
                if (SetProperty(ref _sku, value))
                    ValidateSKU();
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (SetProperty(ref _name, value))
                    ValidateName();
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (SetProperty(ref _price, value))
                    ValidatePrice();
            }
        }

        public int StockQuantity
        {
            get => _stockQuantity;
            set
            {
                if (SetProperty(ref _stockQuantity, value))
                    ValidateStock();
            }
        }

        // ─── Validation ───────────────────────────────────────────────────────────

        private void ValidateSKU()
        {
            ClearErrors(nameof(SKU));
            if (string.IsNullOrWhiteSpace(_sku))
                AddError("SKU is required.", nameof(SKU));
        }

        private void ValidateName()
        {
            ClearErrors(nameof(Name));
            if (string.IsNullOrWhiteSpace(_name))
                AddError("Product name is required.", nameof(Name));
            else if (_name.Length < 2)
                AddError("Product name must be at least 2 characters.", nameof(Name));
        }

        private void ValidatePrice()
        {
            ClearErrors(nameof(Price));
            if (_price < 0)
                AddError("Price cannot be negative.", nameof(Price));
        }

        private void ValidateStock()
        {
            ClearErrors(nameof(StockQuantity));
            if (_stockQuantity < 0)
                AddError("Stock quantity cannot be negative.", nameof(StockQuantity));
        }

        /// <summary>Triggers all property validations at once (used on form submission).</summary>
        public void ValidateAll()
        {
            ValidateSKU();
            ValidateName();
            ValidatePrice();
            ValidateStock();
        }
    }
}
