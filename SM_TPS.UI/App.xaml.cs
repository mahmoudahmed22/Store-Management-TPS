using System.Windows;
using SM_TPS.Core.Interfaces;
using SM_TPS.UI.ViewModels;

namespace SM_TPS.UI
{
    /// <summary>
    /// Application entry point. Handles:
    ///   1. Composing the object graph (manual DI — no container needed at this scale).
    ///   2. Assigning the root DataContext to MainViewModel.
    ///   3. Kicking off async data initialization BEFORE the window is shown,
    ///      keeping the UI thread entirely free.
    ///
    /// This is the ONLY place allowed to reference both the ViewModel and the Window
    /// together (the Composition Root pattern).
    /// </summary>
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // ─── 1. Compose the object graph ─────────────────────────────────────
            IDataService dataService = new InMemoryDataService();
            var mainViewModel = new MainViewModel(dataService);

            // ─── 2. Create and wire the window ───────────────────────────────────
            var mainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };

            // ─── 3. Pre-load all module data asynchronously before showing UI ─────
            //        await suspends this method without blocking the UI thread.
            await mainViewModel.InitializeAsync();

            // ─── 4. Show the window ───────────────────────────────────────────────
            mainWindow.Show();
        }
    }
}
