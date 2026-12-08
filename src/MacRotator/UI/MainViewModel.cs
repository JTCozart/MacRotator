using System.Collections.ObjectModel;
using System.Windows;
using MacRotator.Core;

namespace MacRotator.UI;

public sealed class MainViewModel : ObservableObject
{
    private readonly IWifiAdapterGateway _adapters;
    private readonly IWifiConnectionService _connection;
    private readonly IWifiRadioService _radio;
    private readonly IHotspotService _hotspot;
    private readonly MacRotationWorkflow _workflow;

    private WifiAdapter? _selectedAdapter;
    private bool _isWifiOn;
    private bool _isHotspotOn;
    private bool _isBusy;
    private bool _isApplyingToggle;
    private string _statusText = "Ready.";
    private bool _showNetworks;

    public MainViewModel(IWifiAdapterGateway adapters, IWifiConnectionService connection, IWifiRadioService radio,
        IHotspotService hotspot, MacRotationWorkflow workflow)
    {
        _adapters = adapters;
        _connection = connection;
        _radio = radio;
        _hotspot = hotspot;
        _workflow = workflow;

        RotateCommand = new AsyncCommand(_ => RotateAsync(), () => !IsBusy && SelectedAdapter is not null);
        RestoreCommand = new AsyncCommand(_ => RestoreAsync(), () => !IsBusy && SelectedAdapter is not null);
        RefreshNetworksCommand = new AsyncCommand(_ => LoadNetworksAsync(), () => !IsBusy);
        ConnectCommand = new AsyncCommand(ConnectAsync, () => !IsBusy);
        RefreshAdaptersCommand = new AsyncCommand(_ => LoadAsync());
    }

    public ObservableCollection<WifiAdapter> Adapters { get; } = [];
    public ObservableCollection<StepViewModel> Steps { get; } = [];
    public ObservableCollection<WifiNetwork> Networks { get; } = [];

    public AsyncCommand RotateCommand { get; }
    public AsyncCommand RestoreCommand { get; }
    public AsyncCommand RefreshNetworksCommand { get; }
    public AsyncCommand ConnectCommand { get; }
    public AsyncCommand RefreshAdaptersCommand { get; }

    public WifiAdapter? SelectedAdapter
    {
        get => _selectedAdapter;
        set
        {
            if (!SetField(ref _selectedAdapter, value)) return;
            Raise(nameof(CurrentAddressText));
            RefreshCommands();
        }
    }

    public string CurrentAddressText => SelectedAdapter?.CurrentMac?.ToString() ?? "No Wi-Fi adapter found";

    public bool IsBusy
    {
        get => _isBusy;
        private set { if (SetField(ref _isBusy, value)) { RefreshCommands(); Raise(nameof(CanToggle)); } }
    }

    public bool CanToggle => !IsBusy;

    public string StatusText
    {
        get => _statusText;
        private set => SetField(ref _statusText, value);
    }

    public bool ShowNetworks
    {
        get => _showNetworks;
        private set => SetField(ref _showNetworks, value);
    }

    public bool IsWifiOn
    {
        get => _isWifiOn;
        set
        {
            if (!SetField(ref _isWifiOn, value) || _isApplyingToggle) return;
            _ = ApplyToggleAsync(() => _radio.SetAsync(value), () => { _isWifiOn = !value; Raise(nameof(IsWifiOn)); });
        }
    }

    public bool IsHotspotOn
    {
        get => _isHotspotOn;
        set
        {
            if (!SetField(ref _isHotspotOn, value) || _isApplyingToggle) return;
            _ = ApplyToggleAsync(() => _hotspot.SetAsync(value), () => { _isHotspotOn = !value; Raise(nameof(IsHotspotOn)); });
        }
    }

    public async Task LoadAsync()
    {
        _isApplyingToggle = true;
        try
        {
            var found = await _adapters.FindWifiAdaptersAsync(CancellationToken.None);
            var selectedId = SelectedAdapter?.InterfaceId;
            Adapters.Clear();
            foreach (var adapter in found) Adapters.Add(adapter);
            SelectedAdapter = Adapters.FirstOrDefault(a => a.InterfaceId == selectedId) ?? Adapters.FirstOrDefault();

            IsWifiOn = await _radio.IsOnAsync() ?? false;
            IsHotspotOn = await _hotspot.IsOnAsync();
        }
        finally
        {
            _isApplyingToggle = false;
        }
    }

    private async Task ApplyToggleAsync(Func<Task<OperationResult>> change, Action undo)
    {
        IsBusy = true;
        try
        {
            var result = await change();
            if (!result.Succeeded)
            {
                _isApplyingToggle = true;
                undo();
                _isApplyingToggle = false;
            }
            StatusText = result.Message;
        }
        catch (Exception exception)
        {
            _isApplyingToggle = true;
            undo();
            _isApplyingToggle = false;
            StatusText = exception.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task RotateAsync()
    {
        if (SelectedAdapter is null) return;
        var confirmed = MessageBox.Show(
            "Your Wi-Fi adapter will restart and disconnect for a few seconds. Continue?",
            "Randomize MAC address", MessageBoxButton.OKCancel, MessageBoxImage.Question);
        if (confirmed != MessageBoxResult.OK) return;

        IsBusy = true;
        ShowNetworks = false;
        Steps.Clear();
        foreach (var title in MacRotationWorkflow.StepTitles) Steps.Add(new StepViewModel(title));
        StatusText = "Working...";

        var progress = new Progress<RotationStep>(step =>
        {
            Steps[step.Number].State = step.State;
            Steps[step.Number].Detail = step.Detail;
        });

        try
        {
            var result = await _workflow.RotateAsync(SelectedAdapter, progress, CancellationToken.None);
            StatusText = result.Message;
            await LoadAsync();
            if (result.Succeeded) await LoadNetworksAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task RestoreAsync()
    {
        if (SelectedAdapter is null) return;
        IsBusy = true;
        try
        {
            StatusText = "Restoring the hardware address...";
            await _adapters.SetMacOverrideAsync(SelectedAdapter, null, CancellationToken.None);
            await _adapters.RestartAsync(SelectedAdapter, CancellationToken.None);
            await Task.Delay(TimeSpan.FromSeconds(5));
            await LoadAsync();
            StatusText = $"Hardware address restored: {CurrentAddressText}";
        }
        catch (Exception exception)
        {
            StatusText = exception.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadNetworksAsync()
    {
        var wasBusy = IsBusy;
        IsBusy = true;
        try
        {
            var networks = await _connection.ListNetworksAsync(CancellationToken.None);
            Networks.Clear();
            foreach (var network in networks) Networks.Add(network);
            ShowNetworks = true;
        }
        catch (Exception exception)
        {
            StatusText = exception.Message;
        }
        finally
        {
            IsBusy = wasBusy;
        }
    }

    private async Task ConnectAsync(object? parameter)
    {
        if (parameter is not WifiNetwork network) return;
        IsBusy = true;
        try
        {
            var result = await _connection.ConnectAsync(network.Ssid, CancellationToken.None);
            StatusText = result.Message;
        }
        finally
        {
            IsBusy = false;
        }

        await Task.Delay(TimeSpan.FromSeconds(4));
        await LoadNetworksAsync();
    }

    private void RefreshCommands()
    {
        RotateCommand.Refresh();
        RestoreCommand.Refresh();
        RefreshNetworksCommand.Refresh();
        ConnectCommand.Refresh();
    }
}
