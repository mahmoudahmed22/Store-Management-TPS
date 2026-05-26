using System.Windows;
using SM_TPS.UI.ViewModels;

namespace SM_TPS.UI
{
    /// <summary>
    /// MainWindow code-behind: strictly limited to setting the DataContext
    /// on the ViewModel and calling InitializeAsync to kick off data loading.
    /// No business logic lives here — this is the only acceptable code-behind pattern.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
    }
}