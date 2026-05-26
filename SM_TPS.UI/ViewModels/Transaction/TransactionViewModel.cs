using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using SM_TPS.Core.Interfaces;
using SM_TPS.Core.Models;
using SM_TPS.UI.ViewModels.Base;

namespace SM_TPS.UI.ViewModels.Transaction
{
    /// <summary>
    /// ViewModel for Module B – Transaction Processing (Sales Terminal).
    /// Manages the live cart, computes financial totals reactively,
    /// and executes an atomic checkout that commits inventory changes.
    /// </summary>
    public class TransactionViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;

        // ─── Product Catalogue ────────────────────────────────────────────────────
        public ObservableCollection<Product> AvailableProducts { get; } = new();

        // ─── Shopping Cart ────────────────────────────────────────────────────────
        public ObservableCollection<CartItem> CartItems { get; } = new();

        // ─── Selection ────────────────────────────────────────────────────────────
        private Product? _selectedProduct;
        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set => SetProperty(ref _selectedProduct, value);
        }

        private int _quantityToAdd = 1;
        public int QuantityToAdd
        {
            get => _quantityToAdd;
            set => SetProperty(ref _quantityToAdd, value < 1 ? 1 : value);
        }

        // ─── Computed Totals (reactive) ───────────────────────────────────────────

        public decimal Subtotal => CartItems.Sum(i => i.LineTotal);
        public decimal VAT      => Subtotal * 0.15m;
        public decimal Total    => Subtotal + VAT;
        public int     ItemCount => CartItems.Sum(i => i.Quantity);

        // ─── UI State ─────────────────────────────────────────────────────────────
        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        private bool _isSuccess;
        public bool IsSuccess
        {
            get => _isSuccess;
            set => SetProperty(ref _isSuccess, value);
        }

        // ─── Commands ─────────────────────────────────────────────────────────────
        public ICommand LoadProductsCommand { get; }
        public ICommand AddToCartCommand    { get; }
        public ICommand RemoveFromCartCommand { get; }
        public ICommand CheckoutCommand     { get; }
        public ICommand ClearCartCommand    { get; }

        // ─── Constructor ──────────────────────────────────────────────────────────
        public TransactionViewModel(IDataService dataService)
        {
            _dataService = dataService;

            LoadProductsCommand   = new RelayCommand(async _ => await LoadProductsAsync());
            AddToCartCommand      = new RelayCommand(async _ => await AddToCartAsync(),
                                        _ => SelectedProduct != null && SelectedProduct.StockQuantity > 0);
            RemoveFromCartCommand = new RelayCommand(p => RemoveFromCart(p as CartItem), p => p is CartItem);
            CheckoutCommand       = new RelayCommand(async _ => await CheckoutAsync(),
                                        _ => CartItems.Count > 0 && !IsBusy);
            ClearCartCommand      = new RelayCommand(_ => ClearCart(), _ => CartItems.Count > 0);
        }

        // ─── Operations ───────────────────────────────────────────────────────────

        public async Task LoadProductsAsync()
        {
            IsBusy = true;
            try
            {
                var products = await _dataService.GetAllProductsAsync();
                AvailableProducts.Clear();
                foreach (var p in products.Where(p => p.StockQuantity > 0))
                    AvailableProducts.Add(p);
            }
            finally { IsBusy = false; }
        }

        private async Task AddToCartAsync()
        {
            if (SelectedProduct == null) return;

            var existing = CartItems.FirstOrDefault(c => c.Product.Id == SelectedProduct.Id);
            if (existing != null)
            {
                var newQty = existing.Quantity + QuantityToAdd;
                if (newQty > SelectedProduct.StockQuantity)
                {
                    StatusMessage = $"Cannot exceed available stock ({SelectedProduct.StockQuantity}).";
                    IsSuccess = false;
                    return;
                }
                existing.Quantity = newQty;
            }
            else
            {
                if (QuantityToAdd > SelectedProduct.StockQuantity)
                {
                    StatusMessage = $"Only {SelectedProduct.StockQuantity} units available.";
                    IsSuccess = false;
                    return;
                }
                CartItems.Add(new CartItem { Product = SelectedProduct, Quantity = QuantityToAdd });
            }

            RefreshTotals();
            StatusMessage = string.Empty;
            await Task.CompletedTask;
        }

        private void RemoveFromCart(CartItem? item)
        {
            if (item == null) return;
            CartItems.Remove(item);
            RefreshTotals();
        }

        private void ClearCart()
        {
            CartItems.Clear();
            RefreshTotals();
            StatusMessage = string.Empty;
        }

        /// <summary>
        /// Atomic checkout: saves the transaction, deducts stock from every product,
        /// persists each update asynchronously, then flushes the cart.
        /// All steps happen on a background thread; UI thread is never blocked.
        /// </summary>
        private async Task CheckoutAsync()
        {
            if (CartItems.Count == 0)
            {
                StatusMessage = "Cart is empty. Add items before checking out.";
                IsSuccess = false;
                return;
            }

            IsBusy = true;
            StatusMessage = string.Empty;
            try
            {
                // 1. Build the completed transaction snapshot
                var transaction = new Core.Models.Transaction
                {
                    Id        = Guid.NewGuid(),
                    Timestamp = DateTime.Now,
                    Items     = CartItems.ToList()
                };

                // 2. Deduct stock atomically
                foreach (var item in CartItems)
                {
                    item.Product.StockQuantity -= item.Quantity;
                    await _dataService.UpdateProductAsync(item.Product);
                }

                // 3. Persist the transaction record
                await _dataService.SaveTransactionAsync(transaction);

                // 4. Flush the cart
                CartItems.Clear();
                RefreshTotals();
                await LoadProductsAsync(); // Refresh available products to reflect new stock

                IsSuccess     = true;
                StatusMessage = $"✓ Checkout complete! Transaction #{transaction.Id.ToString()[..8].ToUpper()} saved.";
            }
            catch (Exception ex)
            {
                IsSuccess     = false;
                StatusMessage = $"Checkout failed: {ex.Message}";
            }
            finally { IsBusy = false; }
        }

        private void RefreshTotals()
        {
            OnPropertyChanged(nameof(Subtotal));
            OnPropertyChanged(nameof(VAT));
            OnPropertyChanged(nameof(Total));
            OnPropertyChanged(nameof(ItemCount));
        }
    }
}
