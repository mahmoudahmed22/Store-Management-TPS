using System.Windows.Input;
using SM_TPS.Core.Interfaces;
using SM_TPS.UI.ViewModels.Base;
using SM_TPS.UI.ViewModels.History;
using SM_TPS.UI.ViewModels.Inventory;
using SM_TPS.UI.ViewModels.Transaction;

namespace SM_TPS.UI.ViewModels
{
    /// <summary>
    /// Root ViewModel for the application shell (MainWindow).
    /// Controls navigation between the three feature modules by swapping
    /// the CurrentView property, which the View binds to a ContentControl.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        // ─── Child ViewModels ─────────────────────────────────────────────────────
        public InventoryViewModel    InventoryVM    { get; }
        public TransactionViewModel  TransactionVM  { get; }
        public HistoryViewModel      HistoryVM      { get; }

        // ─── Navigation State ─────────────────────────────────────────────────────
        private ViewModelBase _currentView;
        public ViewModelBase CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        private string _activeModule = "Inventory";
        public string ActiveModule
        {
            get => _activeModule;
            set => SetProperty(ref _activeModule, value);
        }

        // ─── Navigation Commands ──────────────────────────────────────────────────
        public ICommand NavigateInventoryCommand   { get; }
        public ICommand NavigateTransactionCommand { get; }
        public ICommand NavigateHistoryCommand     { get; }

        // ─── Constructor ──────────────────────────────────────────────────────────
        public MainViewModel(IDataService dataService)
        {
            InventoryVM   = new InventoryViewModel(dataService);
            TransactionVM = new TransactionViewModel(dataService);
            HistoryVM     = new HistoryViewModel(dataService);

            // Default view on startup
            _currentView = InventoryVM;

            NavigateInventoryCommand   = new RelayCommand(_ => NavigateTo("Inventory"));
            NavigateTransactionCommand = new RelayCommand(_ => NavigateTo("Transaction"));
            NavigateHistoryCommand     = new RelayCommand(_ => NavigateTo("History"));
        }

        private void NavigateTo(string module)
        {
            ActiveModule = module;
            CurrentView = module switch
            {
                "Inventory"   => InventoryVM,
                "Transaction" => TransactionVM,
                "History"     => HistoryVM,
                _             => InventoryVM
            };
        }

        /// <summary>Called once on startup to pre-load data across all modules.</summary>
        public async System.Threading.Tasks.Task InitializeAsync()
        {
            await InventoryVM.LoadProductsAsync();
            await TransactionVM.LoadProductsAsync();
            await HistoryVM.LoadHistoryAsync();
        }
    }
}
