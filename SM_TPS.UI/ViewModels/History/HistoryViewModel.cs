using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using SM_TPS.Core.Interfaces;
using SM_TPS.Core.Models;
using SM_TPS.UI.ViewModels.Base;

namespace SM_TPS.UI.ViewModels.History
{
    /// <summary>
    /// ViewModel for Module C – Transaction History and Auditing.
    /// Provides a master-detail searchable view of all completed transactions.
    ///
    /// Note: The fully qualified type SM_TPS.Core.Models.Transaction is used
    /// explicitly throughout this file because the sibling namespace
    /// SM_TPS.UI.ViewModels.Transaction would otherwise shadow the model class name.
    /// </summary>
    public class HistoryViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;

        // ─── Collections ──────────────────────────────────────────────────────────
        private ObservableCollection<SM_TPS.Core.Models.Transaction> _allTransactions = new();

        public ObservableCollection<SM_TPS.Core.Models.Transaction> FilteredTransactions { get; } = new();

        // ─── Selection (Master-Detail) ────────────────────────────────────────────
        private SM_TPS.Core.Models.Transaction? _selectedTransaction;
        public SM_TPS.Core.Models.Transaction? SelectedTransaction
        {
            get => _selectedTransaction;
            set => SetProperty(ref _selectedTransaction, value);
        }

        // ─── Search ───────────────────────────────────────────────────────────────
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

        // ─── UI State ─────────────────────────────────────────────────────────────
        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        // ─── Summary Stats ────────────────────────────────────────────────────────
        public int TotalTransactions => _allTransactions.Count;
        public decimal GrandTotal    => _allTransactions.Sum(t => t.TotalAmount);

        // ─── Commands ─────────────────────────────────────────────────────────────
        public ICommand LoadHistoryCommand { get; }
        public ICommand RefreshCommand     { get; }

        // ─── Constructor ──────────────────────────────────────────────────────────
        public HistoryViewModel(IDataService dataService)
        {
            _dataService       = dataService;
            LoadHistoryCommand = new RelayCommand(async _ => await LoadHistoryAsync());
            RefreshCommand     = new RelayCommand(async _ => await LoadHistoryAsync());
        }

        // ─── Data Operations ──────────────────────────────────────────────────────
        public async Task LoadHistoryAsync()
        {
            IsBusy = true;
            try
            {
                var transactions = await _dataService.GetAllTransactionsAsync();
                _allTransactions = new ObservableCollection<SM_TPS.Core.Models.Transaction>(transactions);
                ApplySearch();
                OnPropertyChanged(nameof(TotalTransactions));
                OnPropertyChanged(nameof(GrandTotal));
            }
            finally { IsBusy = false; }
        }

        private void ApplySearch()
        {
            FilteredTransactions.Clear();

            var results = string.IsNullOrWhiteSpace(SearchText)
                ? _allTransactions
                : new ObservableCollection<SM_TPS.Core.Models.Transaction>(
                    _allTransactions.Where(t =>
                        t.Id.ToString().Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                        t.Timestamp.ToString("g").Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                        t.TotalAmount.ToString("C").Contains(SearchText, StringComparison.OrdinalIgnoreCase)));

            foreach (var t in results)
                FilteredTransactions.Add(t);
        }
    }
}
