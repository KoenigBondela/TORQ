using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using TORQ.Models;
using TORQ.Services;

namespace TORQ.ViewModels;

/// <summary>
/// View model of the "Repair order management" module:
/// order list, search/filter, details, create/edit form and status changes.
/// </summary>
public class RepairOrderViewModel : ViewModelBase
{
    private const string AllStatusesLabel = "Все статусы";

    private readonly RepairOrderService _service;

    private string _searchText = string.Empty;
    private string _selectedStatusFilter = AllStatusesLabel;
    private bool _isListView = true;
    private bool _isDetailsView;
    private bool _isFormView;

    private RepairOrder? _currentOrder;
    private string _selectedStatusForChange = string.Empty;
    private string _validationError = string.Empty;

    private Client? _selectedClient;
    private Vehicle? _selectedVehicle;
    private Mechanic? _selectedMechanic;
    private string _faultDescription = string.Empty;
    private DateTime? _createdDate;
    private DateTime? _plannedEndDate;
    private string _totalCostText = "0";
    private string _newWorkName = string.Empty;
    private string _newWorkPriceText = string.Empty;

    private bool _isEditing;
    private int? _editingOrderId;
    private string _editingOrderNumber = string.Empty;
    private OrderStatus _editingStatus = OrderStatus.Принят;
    private string _formTitle = "Новый заказ";
    private string _saveButtonText = "Создать заказ";

    public RepairOrderViewModel(RepairOrderService service)
    {
        _service = service;

        StatusFilters = new List<string> { AllStatusesLabel };
        StatusFilters.AddRange(StatusNames);

        NewOrderCommand = new RelayCommand(StartCreate);
        OpenOrderCommand = new RelayCommand(p =>
        {
            if (p is RepairOrder order)
                OpenDetails(order.Id);
        });
        BackToListCommand = new RelayCommand(ShowList);
        EditOrderCommand = new RelayCommand(
            () => { if (CurrentOrder != null) StartEdit(CurrentOrder.Id); },
            () => CurrentOrder != null);
        DeleteOrderCommand = new RelayCommand(DeleteCurrent, () => CurrentOrder != null);
        SaveOrderCommand = new RelayCommand(SaveOrder);
        CancelEditCommand = new RelayCommand(CancelEdit);
        AddWorkCommand = new RelayCommand(AddWork);
        RemoveWorkCommand = new RelayCommand(p => RemoveWork(p as RepairWork));
        ChangeStatusCommand = new RelayCommand(ChangeStatus, () =>
            CurrentOrder != null &&
            !string.IsNullOrWhiteSpace(SelectedStatusForChange) &&
            SelectedStatusForChange != CurrentOrder.StatusDisplay);

        LoadOrders();
    }

    public event EventHandler? OrdersChanged;

    public ObservableCollection<RepairOrder> Orders { get; } = new();
    public ObservableCollection<Vehicle> AvailableVehicles { get; } = new();
    public ObservableCollection<RepairWork> FormWorks { get; } = new();

    public List<string> StatusFilters { get; }
    public List<string> StatusNames { get; } = OrderStatusExtensions.AllStatuses.Select(s => s.ToRussian()).ToList();

    public List<Client> Clients { get; private set; } = new();
    public List<Vehicle> Vehicles { get; private set; } = new();
    public List<Mechanic> Mechanics { get; private set; } = new();

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                LoadOrders();
        }
    }

    public string SelectedStatusFilter
    {
        get => _selectedStatusFilter;
        set
        {
            if (SetProperty(ref _selectedStatusFilter, value))
                LoadOrders();
        }
    }

    public bool IsListView
    {
        get => _isListView;
        private set => SetProperty(ref _isListView, value);
    }

    public bool IsDetailsView
    {
        get => _isDetailsView;
        private set => SetProperty(ref _isDetailsView, value);
    }

    public bool IsFormView
    {
        get => _isFormView;
        private set => SetProperty(ref _isFormView, value);
    }

    public RepairOrder? CurrentOrder
    {
        get => _currentOrder;
        private set
        {
            if (!SetProperty(ref _currentOrder, value))
                return;

            OnPropertyChanged(nameof(DetailsTitle));
            EditOrderCommand?.RaiseCanExecuteChanged();
            DeleteOrderCommand?.RaiseCanExecuteChanged();
            ChangeStatusCommand?.RaiseCanExecuteChanged();
        }
    }

    public string DetailsTitle => CurrentOrder == null ? "Заказ" : $"Заказ № {CurrentOrder.OrderNumber}";

    public string SelectedStatusForChange
    {
        get => _selectedStatusForChange;
        set
        {
            if (SetProperty(ref _selectedStatusForChange, value))
                ChangeStatusCommand?.RaiseCanExecuteChanged();
        }
    }

    public string ValidationError
    {
        get => _validationError;
        set
        {
            if (SetProperty(ref _validationError, value))
                OnPropertyChanged(nameof(HasValidationError));
        }
    }

    public bool HasValidationError => !string.IsNullOrWhiteSpace(ValidationError);

    public Client? SelectedClient
    {
        get => _selectedClient;
        set
        {
            if (SetProperty(ref _selectedClient, value))
                UpdateAvailableVehicles();
        }
    }

    public Vehicle? SelectedVehicle
    {
        get => _selectedVehicle;
        set => SetProperty(ref _selectedVehicle, value);
    }

    public Mechanic? SelectedMechanic
    {
        get => _selectedMechanic;
        set => SetProperty(ref _selectedMechanic, value);
    }

    public string FaultDescription
    {
        get => _faultDescription;
        set => SetProperty(ref _faultDescription, value);
    }

    public DateTime? CreatedDate
    {
        get => _createdDate;
        set => SetProperty(ref _createdDate, value);
    }

    public DateTime? PlannedEndDate
    {
        get => _plannedEndDate;
        set => SetProperty(ref _plannedEndDate, value);
    }

    public string TotalCostText
    {
        get => _totalCostText;
        set => SetProperty(ref _totalCostText, value);
    }

    public string NewWorkName
    {
        get => _newWorkName;
        set => SetProperty(ref _newWorkName, value);
    }

    public string NewWorkPriceText
    {
        get => _newWorkPriceText;
        set => SetProperty(ref _newWorkPriceText, value);
    }

    public string FormTitle
    {
        get => _formTitle;
        private set => SetProperty(ref _formTitle, value);
    }

    public string SaveButtonText
    {
        get => _saveButtonText;
        private set => SetProperty(ref _saveButtonText, value);
    }

    public bool HasNoOrders => Orders.Count == 0;

    public string FoundCountText =>
        $"Найдено: {Orders.Count} {Pluralize(Orders.Count, "заказ", "заказа", "заказов")}";

    public string WorksSumText =>
        $"Итого по работам: {RepairOrder.FormatMoney(FormWorks.Sum(w => w.Price))}";

    public RelayCommand NewOrderCommand { get; }
    public RelayCommand OpenOrderCommand { get; }
    public RelayCommand BackToListCommand { get; }
    public RelayCommand EditOrderCommand { get; }
    public RelayCommand DeleteOrderCommand { get; }
    public RelayCommand SaveOrderCommand { get; }
    public RelayCommand CancelEditCommand { get; }
    public RelayCommand AddWorkCommand { get; }
    public RelayCommand RemoveWorkCommand { get; }
    public RelayCommand ChangeStatusCommand { get; }

    public void LoadOrders()
    {
        OrderStatus? statusFilter = null;
        if (!string.IsNullOrWhiteSpace(SelectedStatusFilter) &&
            SelectedStatusFilter != AllStatusesLabel &&
            OrderStatusExtensions.TryParseRussian(SelectedStatusFilter, out var parsed))
        {
            statusFilter = parsed;
        }

        var result = _service.GetOrders(SearchText, statusFilter);
        Orders.Clear();
        foreach (var order in result)
            Orders.Add(order);

        OnPropertyChanged(nameof(HasNoOrders));
        OnPropertyChanged(nameof(FoundCountText));
    }

    private void LoadReferenceData()
    {
        Clients = _service.GetClients();
        Vehicles = _service.GetVehicles();
        Mechanics = _service.GetMechanics();

        OnPropertyChanged(nameof(Clients));
        OnPropertyChanged(nameof(Vehicles));
        OnPropertyChanged(nameof(Mechanics));
    }

    private void UpdateAvailableVehicles()
    {
        AvailableVehicles.Clear();

        if (SelectedClient != null)
        {
            foreach (var vehicle in Vehicles.Where(v => v.ClientId == SelectedClient.Id))
                AvailableVehicles.Add(vehicle);
        }

        if (SelectedVehicle != null &&
            (SelectedClient == null || SelectedVehicle.ClientId != SelectedClient.Id))
        {
            SelectedVehicle = null;
        }

        if (SelectedVehicle == null && AvailableVehicles.Count == 1)
            SelectedVehicle = AvailableVehicles[0];
    }

    private void StartCreate()
    {
        LoadReferenceData();

        _isEditing = false;
        _editingOrderId = null;
        _editingOrderNumber = string.Empty;
        _editingStatus = OrderStatus.Принят;

        SelectedClient = null;
        AvailableVehicles.Clear();
        SelectedVehicle = null;
        SelectedMechanic = null;

        FaultDescription = string.Empty;
        CreatedDate = DateTime.Today;
        PlannedEndDate = DateTime.Today.AddDays(3);

        FormWorks.Clear();
        OnPropertyChanged(nameof(WorksSumText));
        NewWorkName = string.Empty;
        NewWorkPriceText = string.Empty;
        TotalCostText = "0";

        ValidationError = string.Empty;
        FormTitle = "Новый заказ";
        SaveButtonText = "Создать заказ";

        IsListView = false;
        IsDetailsView = false;
        IsFormView = true;
    }

    private void StartEdit(int orderId)
    {
        var order = _service.GetOrder(orderId);
        if (order == null)
            return;

        LoadReferenceData();

        _isEditing = true;
        _editingOrderId = order.Id;
        _editingOrderNumber = order.OrderNumber;
        _editingStatus = order.Status;

        SelectedClient = null;
        AvailableVehicles.Clear();
        SelectedVehicle = null;
        SelectedMechanic = null;

        SelectedClient = Clients.FirstOrDefault(c => c.Id == order.ClientId);
        SelectedVehicle = AvailableVehicles.FirstOrDefault(v => v.Id == order.VehicleId)
                          ?? Vehicles.FirstOrDefault(v => v.Id == order.VehicleId);
        SelectedMechanic = Mechanics.FirstOrDefault(m => m.Id == order.MechanicId);

        FaultDescription = order.FaultDescription;
        CreatedDate = order.CreatedDate.Date;
        PlannedEndDate = order.PlannedEndDate.Date;

        FormWorks.Clear();
        foreach (var work in order.Works.OrderBy(w => w.Id))
            FormWorks.Add(new RepairWork { Id = work.Id, Name = work.Name, Price = work.Price });
        OnPropertyChanged(nameof(WorksSumText));

        NewWorkName = string.Empty;
        NewWorkPriceText = string.Empty;
        TotalCostText = FormatDecimalInput(order.TotalCost);

        ValidationError = string.Empty;
        FormTitle = $"Редактирование заказа № {order.OrderNumber}";
        SaveButtonText = "Сохранить изменения";

        IsListView = false;
        IsDetailsView = false;
        IsFormView = true;
    }

    private void OpenDetails(int orderId)
    {
        var order = _service.GetOrder(orderId);
        if (order == null)
            return;

        CurrentOrder = order;
        SelectedStatusForChange = order.StatusDisplay;

        IsListView = false;
        IsDetailsView = true;
        IsFormView = false;
    }

    private void ShowList()
    {
        IsListView = true;
        IsDetailsView = false;
        IsFormView = false;
    }

    private void CancelEdit()
    {
        ValidationError = string.Empty;

        if (_isEditing && _editingOrderId.HasValue)
            OpenDetails(_editingOrderId.Value);
        else
            ShowList();
    }

    private void AddWork()
    {
        var name = NewWorkName.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            ValidationError = "Введите наименование ремонтной работы.";
            return;
        }

        if (!TryParseDecimal(NewWorkPriceText, out var price) || price < 0)
        {
            ValidationError = "Укажите корректную стоимость работы (неотрицательное число).";
            return;
        }

        ValidationError = string.Empty;
        FormWorks.Add(new RepairWork { Name = name, Price = Math.Round(price, 2) });
        NewWorkName = string.Empty;
        NewWorkPriceText = string.Empty;
        RecalculateTotalFromWorks();
    }

    private void RemoveWork(RepairWork? work)
    {
        if (work == null)
            return;

        FormWorks.Remove(work);
        RecalculateTotalFromWorks();
    }

    private void RecalculateTotalFromWorks()
    {
        TotalCostText = FormatDecimalInput(FormWorks.Sum(w => w.Price));
        OnPropertyChanged(nameof(WorksSumText));
    }

    private void SaveOrder()
    {
        ValidationError = string.Empty;

        if (SelectedClient == null)
        {
            ValidationError = "Выберите клиента.";
            return;
        }

        if (SelectedVehicle == null)
        {
            ValidationError = "Выберите автомобиль.";
            return;
        }

        if (SelectedMechanic == null)
        {
            ValidationError = "Выберите ответственного механика.";
            return;
        }

        if (string.IsNullOrWhiteSpace(FaultDescription))
        {
            ValidationError = "Введите описание неисправности.";
            return;
        }

        if (!CreatedDate.HasValue)
        {
            ValidationError = "Укажите дату создания заказа.";
            return;
        }

        if (!PlannedEndDate.HasValue)
        {
            ValidationError = "Укажите планируемую дату завершения.";
            return;
        }

        if (PlannedEndDate.Value.Date < CreatedDate.Value.Date)
        {
            ValidationError = "Планируемая дата завершения не может быть раньше даты создания.";
            return;
        }

        if (!TryParseDecimal(TotalCostText, out var totalCost) || totalCost < 0)
        {
            ValidationError = "Укажите корректную стоимость ремонта (неотрицательное число).";
            return;
        }

        var order = new RepairOrder
        {
            Id = _editingOrderId ?? 0,
            OrderNumber = _isEditing ? _editingOrderNumber : string.Empty,
            ClientId = SelectedClient.Id,
            VehicleId = SelectedVehicle.Id,
            MechanicId = SelectedMechanic.Id,
            FaultDescription = FaultDescription.Trim(),
            TotalCost = Math.Round(totalCost, 2),
            CreatedDate = CreatedDate.Value.Date,
            PlannedEndDate = PlannedEndDate.Value.Date,
            Status = _isEditing ? _editingStatus : OrderStatus.Принят,
            Works = FormWorks
                .Select(w => new RepairWork
                {
                    Id = w.Id,
                    Name = w.Name.Trim(),
                    Price = Math.Round(w.Price, 2)
                })
                .ToList()
        };

        try
        {
            var saved = _isEditing && _editingOrderId.HasValue
                ? _service.UpdateOrder(order)
                : _service.CreateOrder(order);

            LoadOrders();
            OrdersChanged?.Invoke(this, EventArgs.Empty);
            OpenDetails(saved.Id);
        }
        catch (Exception ex)
        {
            ValidationError = ex.Message;
        }
    }

    private void ChangeStatus()
    {
        if (CurrentOrder == null || string.IsNullOrWhiteSpace(SelectedStatusForChange))
            return;

        if (!OrderStatusExtensions.TryParseRussian(SelectedStatusForChange, out var newStatus))
            return;

        try
        {
            var updated = _service.ChangeStatus(CurrentOrder.Id, newStatus);
            CurrentOrder = updated;
            SelectedStatusForChange = updated.StatusDisplay;
            LoadOrders();
            OrdersChanged?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void DeleteCurrent()
    {
        if (CurrentOrder == null)
            return;

        var result = MessageBox.Show(
            $"Удалить заказ № {CurrentOrder.OrderNumber}?\nЭто действие нельзя отменить.",
            "Удаление заказа",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            _service.DeleteOrder(CurrentOrder.Id);
            CurrentOrder = null;
            ShowList();
            LoadOrders();
            OrdersChanged?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private static string FormatDecimalInput(decimal value) =>
        value.ToString("0.##", CultureInfo.CurrentCulture);

    private static bool TryParseDecimal(string? text, out decimal value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text))
            return false;

        var normalized = text.Trim()
            .Replace(" ", string.Empty)
            .Replace("\u00A0", string.Empty)
            .Replace("₽", string.Empty);

        if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.CurrentCulture, out value))
            return true;

        normalized = normalized.Replace(',', '.');
        return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }

    private static string Pluralize(int count, string one, string few, string many)
    {
        var n = Math.Abs(count) % 100;
        if (n >= 11 && n <= 19)
            return many;

        var n1 = n % 10;
        if (n1 == 1)
            return one;
        if (n1 >= 2 && n1 <= 4)
            return few;
        return many;
    }
}
