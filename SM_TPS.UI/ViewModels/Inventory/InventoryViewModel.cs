using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using SM_TPS.Core.Interfaces;
using SM_TPS.Core.Models;
using SM_TPS.UI.ViewModels.Base;

namespace SM_TPS.UI.ViewModels.Inventory
{
    /// <summary>
    /// ViewModel for Module A – Inventory Control.
    /// Exposes full CRUD commands for products and manages the
    /// master-detail selection state entirely in memory.
    /// No UI namespaces or control references exist here.
    /// </summary>
    public class InventoryViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;

        // ─── Observable Collections ───────────────────────────────────────────────

        /// <summary>The full list of products displayed in the DataGrid.</summary>
        public ObservableCollection<Product> Products { get; } = new();

        // ─── Selection / Form State ───────────────────────────────────────────────

        private Product? _selectedProduct;
        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                if (SetProperty(ref _selectedProduct, value))
                    PopulateForm(value);
            }
        }

        // ─── Form-Bound Properties (Edit / Add form fields) ───────────────────────

        private string _formSku = string.Empty;
        public string FormSKU
        {
            get => _formSku;
            set => SetProperty(ref _formSku, value);
        }

        private string _formName = string.Empty;
        public string FormName
        {
            get => _formName;
            set => SetProperty(ref _formName, value);
        }

        private string _formPrice = string.Empty;
        public string FormPrice
        {
            get => _formPrice;
            set => SetProperty(ref _formPrice, value);
        }

        private string _formStock = string.Empty;
        public string FormStock
        {
            get => _formStock;
            set => SetProperty(ref _formStock, value);
        }

        private string _formError = string.Empty;
        public string FormError
        {
            get => _formError;
            set => SetProperty(ref _formError, value);
        }

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    ApplySearch();
            }
        }

        private ObservableCollection<Product> _filteredProducts = new();
        public ObservableCollection<Product> FilteredProducts
        {
            get => _filteredProducts;
            private set => SetProperty(ref _filteredProducts, value);
        }

        // ─── Commands ─────────────────────────────────────────────────────────────

        public ICommand LoadProductsCommand { get; }
        public ICommand AddProductCommand { get; }
        public ICommand SaveProductCommand { get; }
        public ICommand DeleteProductCommand { get; }
        public ICommand ClearFormCommand { get; }

        // ─── Constructor ──────────────────────────────────────────────────────────

        public InventoryViewModel(IDataService dataService)
        {
            _dataService = dataService;

            LoadProductsCommand = new RelayCommand(async _ => await LoadProductsAsync());
            AddProductCommand   = new RelayCommand(_ => ClearForm());
            SaveProductCommand  = new RelayCommand(async _ => await SaveProductAsync());
            DeleteProductCommand = new RelayCommand(async _ => await DeleteProductAsync(), _ => SelectedProduct != null);
            ClearFormCommand    = new RelayCommand(_ => ClearForm());
        }

        // ─── Data Operations (async) ──────────────────────────────────────────────

        public async Task LoadProductsAsync()
        {
            IsBusy = true;
            try
            {
                var products = await _dataService.GetAllProductsAsync();
                Products.Clear();
                foreach (var p in products) Products.Add(p);
                ApplySearch();
            }
            finally { IsBusy = false; }
        }

        private async Task SaveProductAsync()
        {
            FormError = string.Empty;

            // ─ Validate ──────────────────────────────────────────────────────────
            if (string.IsNullOrWhiteSpace(FormSKU))  { FormError = "SKU is required."; return; }
            if (string.IsNullOrWhiteSpace(FormName)) { FormError = "Product name is required."; return; }
            if (!decimal.TryParse(FormPrice, out var price) || price < 0)  { FormError = "Enter a valid non-negative price."; return; }
            if (!int.TryParse(FormStock, out var stock) || stock < 0)      { FormError = "Enter a valid non-negative stock quantity."; return; }

            IsBusy = true;
            try
            {
                if (SelectedProduct == null)
                {
                    // ─ ADD ──────────────────────────────────────────────────────
                    var newProduct = new Product
                    {
                        Id = Guid.NewGuid(),
                        SKU = FormSKU,
                        Name = FormName,
                        Price = price,
                        StockQuantity = stock
                    };
                    await _dataService.AddProductAsync(newProduct);
                    Products.Add(newProduct);
                }
                else
                {
                    // ─ UPDATE ────────────────────────────────────────────────────
                    SelectedProduct.SKU = FormSKU;
                    SelectedProduct.Name = FormName;
                    SelectedProduct.Price = price;
                    SelectedProduct.StockQuantity = stock;
                    await _dataService.UpdateProductAsync(SelectedProduct);
                }

                ApplySearch();
                ClearForm();
            }
            finally { IsBusy = false; }
        }

        private async Task DeleteProductAsync()
        {
            if (SelectedProduct == null) return;
            IsBusy = true;
            try
            {
                await _dataService.DeleteProductAsync(SelectedProduct.Id);
                Products.Remove(SelectedProduct);
                ApplySearch();
                ClearForm();
            }
            finally { IsBusy = false; }
        }

        // ─── Helpers ──────────────────────────────────────────────────────────────

        private void PopulateForm(Product? p)
        {
            FormSKU   = p?.SKU ?? string.Empty;
            FormName  = p?.Name ?? string.Empty;
            FormPrice = p?.Price.ToString("F2") ?? string.Empty;
            FormStock = p?.StockQuantity.ToString() ?? string.Empty;
            FormError = string.Empty;
        }

        private void ClearForm()
        {
            SelectedProduct = null;
            FormSKU = FormName = FormPrice = FormStock = FormError = string.Empty;
        }

        private void ApplySearch()
        {
            var filtered = string.IsNullOrWhiteSpace(SearchText)
                ? Products
                : new ObservableCollection<Product>(
                    Products.Where(p =>
                        p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                        p.SKU.Contains(SearchText,  StringComparison.OrdinalIgnoreCase)));

            FilteredProducts = new ObservableCollection<Product>(filtered);
        }
    }
}
