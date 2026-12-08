using System.Windows;
using MacRotator.Core;
using MacRotator.Infrastructure;

namespace MacRotator.UI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var commands = new ProcessCommandRunner();
        var adapters = new SystemWifiAdapterGateway(commands);
        var connection = new NetshWifiConnectionService(commands);
        var workflow = new MacRotationWorkflow(adapters, connection, new MacAddressGenerator(new Random()), new TaskWaiter());
        var viewModel = new MainViewModel(adapters, connection, new WifiRadioService(), new MobileHotspotService(), workflow);

        DataContext = viewModel;
        Loaded += async (_, _) => await viewModel.LoadAsync();
    }
}
