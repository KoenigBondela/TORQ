using TORQ.Models;
using TORQ.Services;

namespace TORQ.ViewModels;

/// <summary>
/// View model of the main window: navigation and summary statistics.
/// </summary>
public class MainViewModel : ViewModelBase
{
    private readonly RepairOrderService _service;

    private string _globalSearchText = string.Empty;
    private bool _isHomeSelected = true;
    private bool _isOrdersSelected;
    private int _totalOrders;
    private int _inWorkOrders;
    private int _waitingOrders;
    private int _readyOrders;

    public RepairOrderViewModel Orders { get; }

    public bool IsHomeSelected
    {
        get => _isHomeSelected;
        set
        {
            if (!value || _isHomeSelected)
                return;

            _isHomeSelected = true;
            _isOrdersSelected = false;
            OnPropertyChanged(nameof(IsHomeSelected));
            OnPropertyChanged(nameof(IsOrdersSelected));
            OnPropertyChanged(nameof(IsHomeVisible));
            OnPropertyChanged(nameof(IsOrdersVisible));
        }
    }

    public bool IsOrdersSelected
    {
        get => _isOrdersSelected;
        set
        {
            if (!value || _isOrdersSelected)
                return;

            _isOrdersSelected = true;
            _isHomeSelected = false;
            OnPropertyChanged(nameof(IsHomeSelected));
            OnPropertyChanged(nameof(IsOrdersSelected));
            OnPropertyChanged(nameof(IsHomeVisible));
            OnPropertyChanged(nameof(IsOrdersVisible));
        }
    }

    public bool IsHomeVisible => IsHomeSelected;
    public bool IsOrdersVisible => IsOrdersSelected;

    public string GlobalSearchText
    {
        get => _globalSearchText;
        set
        {
            if (!SetProperty(ref _globalSearchText, value))
                return;

            OnPropertyChanged(nameof(HasSearchText));
            ClearSearchCommand.RaiseCanExecuteChanged();

            Orders.SearchText = value;

            if (!string.IsNullOrWhiteSpace(value) && !Orders.IsFormView)
                ShowOrders();
        }
    }

    public bool HasSearchText => !string.IsNullOrWhiteSpace(GlobalSearchText);

    public int TotalOrders
    {
        get => _totalOrders;
        private set => SetProperty(ref _totalOrders, value);
    }

    public int InWorkOrders
    {
        get => _inWorkOrders;
        private set => SetProperty(ref _inWorkOrders, value);
    }

    public int WaitingOrders
    {
        get => _waitingOrders;
        private set => SetProperty(ref _waitingOrders, value);
    }

    public int ReadyOrders
    {
        get => _readyOrders;
        private set => SetProperty(ref _readyOrders, value);
    }

    public RelayCommand ShowHomeCommand { get; }
    public RelayCommand ShowOrdersCommand { get; }
    public RelayCommand ClearSearchCommand { get; }

    public MainViewModel()
    {
        _service = new RepairOrderService(new RepairOrderRepository());
        Orders = new RepairOrderViewModel(_service);
        Orders.OrdersChanged += (_, _) => RefreshStatistics();

        ShowHomeCommand = new RelayCommand(ShowHome);
        ShowOrdersCommand = new RelayCommand(ShowOrders);
        ClearSearchCommand = new RelayCommand(
            () => GlobalSearchText = string.Empty,
            () => HasSearchText);

        RefreshStatistics();
    }

    private void ShowHome()
    {
        IsHomeSelected = true;
    }

    private void ShowOrders()
    {
        IsOrdersSelected = true;
    }

    public void RefreshStatistics()
    {
        var orders = _service.GetOrders();
        TotalOrders = orders.Count;
        InWorkOrders = orders.Count(o =>
            o.Status is OrderStatus.Диагностика or OrderStatus.Ремонт or OrderStatus.Проверка);
        WaitingOrders = orders.Count(o =>
            o.Status is OrderStatus.Принят or OrderStatus.ОжиданиеСогласования or OrderStatus.ОжиданиеЗапчастей);
        ReadyOrders = orders.Count(o => o.Status == OrderStatus.Готов);
    }
}
