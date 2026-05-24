using ArduinoInventory.Core.Models;
using ArduinoInventory.Core.Services;
using ArduinoInventory.Data.Context;
using ArduinoInventory.WPF.Commands;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace ArduinoInventory.WPF.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly ApplicationDbContext _db;
    private readonly InventoryService _service = new();

    private ObservableCollection<ArduinoKit> _kits = new();
    private ObservableCollection<Teacher> _teachers = new();
    private ArduinoKit? _selectedKit;
    private ArduinoKit? _editingKit;
    private bool _isEditing = false;
    private string _searchText = "";
    private string _selectedSort = "";

    public ObservableCollection<ArduinoKit> Kits
    {
        get => _kits;
        set
        {
            _kits = value;
            Notify();
        }
    }

    public ObservableCollection<Teacher> Teachers
    {
        get => _teachers;
        set
        {
            _teachers = value;
            Notify();
        }
    }

    public List<string> SortItems { get; } = new List<string>
    {
        "ФИО",
        "Инвентарный номер",
        "Тип",
        "Стоимость",
        "Расположение"
    };

    public string SearchText
    {
        get => _searchText;
        set
        {
            _searchText = value;
            Search();
            Notify();
        }
    }

    public string SelectedSort
    {
        get => _selectedSort;
        set
        {
            _selectedSort = value;
            Sort();
            Notify();
        }
    }

    public ArduinoKit? SelectedKit
    {
        get => _selectedKit;
        set
        {
            _selectedKit = value;
            Notify();
            if (value != null && !value.IsNew)
            {
                StartEditing(value);
            }
        }
    }

    public bool IsEditing
    {
        get => _isEditing;
        set
        {
            _isEditing = value;
            Notify();
        }
    }

    public string EditInventoryNumber
    {
        get => _editingKit?.InventoryNumber ?? "";
        set
        {
            if (_editingKit != null)
            {
                _editingKit.InventoryNumber = value;
                Notify();
            }
        }
    }

    public string EditKitType
    {
        get => _editingKit?.KitType ?? "";
        set
        {
            if (_editingKit != null)
            {
                _editingKit.KitType = value;
                Notify();
            }
        }
    }

    public decimal EditPrice
    {
        get => _editingKit?.Price ?? 0;
        set
        {
            if (_editingKit != null)
            {
                _editingKit.Price = value;
                Notify();
            }
        }
    }

    public string EditLocation
    {
        get => _editingKit?.Location ?? "";
        set
        {
            if (_editingKit != null)
            {
                _editingKit.Location = value;
                Notify();
            }
        }
    }

    public int EditTeacherId
    {
        get => _editingKit?.TeacherId ?? 0;
        set
        {
            if (_editingKit != null)
            {
                _editingKit.TeacherId = value;
                Notify();
            }
        }
    }

    public Teacher? EditTeacher
    {
        get => Teachers.FirstOrDefault(t => t.TeacherId == EditTeacherId);
        set
        {
            if (value != null && _editingKit != null)
            {
                EditTeacherId = value.TeacherId;
            }
        }
    }

    public ICommand AddCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelEditCommand { get; }

    public MainViewModel(ApplicationDbContext context)
    {
        _db = context;

        AddCommand = new RelayCommand(Add);
        DeleteCommand = new RelayCommand(Delete, CanDelete);
        SaveCommand = new RelayCommand(Save, CanSave);
        CancelEditCommand = new RelayCommand(CancelEdit);

        Load();
    }

    public void Load()
    {
        try
        {
            _teachers.Clear();
            var teachersList = _db.Teachers.ToList();
            foreach (var teacher in teachersList)
            {
                _teachers.Add(teacher);
            }

            _kits.Clear();
            var kitsList = _db.Kits
                .Include(x => x.Teacher)
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            foreach (var kit in kitsList)
            {
                kit.IsNew = false;
                _kits.Add(kit);
            }

            CancelEdit();
            Notify(nameof(Kits));
            Notify(nameof(Teachers));
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    public void Add()
    {
        var newKit = new ArduinoKit
        {
            KitId = 0,
            InventoryNumber = "",
            KitType = "",
            Price = 0,
            Location = "",
            TeacherId = Teachers.Any() ? Teachers.First().TeacherId : 0,
            IsNew = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _kits.Add(newKit);
        StartEditing(newKit);
        Notify(nameof(Kits));
    }

    public void Delete()
    {
        if (SelectedKit == null)
        {
            MessageBox.Show("Выберите набор для удаления!", "Внимание",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (SelectedKit.IsNew)
        {
            _kits.Remove(SelectedKit);
            if (_editingKit == SelectedKit)
            {
                CancelEdit();
            }
            return;
        }

        var result = MessageBox.Show(
            $"Удалить набор:\n" +
            $"Инвентарный номер: {SelectedKit.InventoryNumber}\n" +
            $"Тип: {SelectedKit.KitType}\n" +
            $"Ответственный: {SelectedKit.Teacher?.FullName}\n\n" +
            $"Это действие нельзя отменить!",
            "Подтверждение удаления",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            try
            {
                // Очищаем трекер изменений
                _db.ChangeTracker.Clear();

                // Находим набор в БД
                var kitToDelete = _db.Kits.Find(SelectedKit.KitId);

                if (kitToDelete != null)
                {
                    _db.Kits.Remove(kitToDelete);
                    int rowsAffected = _db.SaveChanges();

                    if (rowsAffected > 0)
                    {
                        // Удаляем из локальной коллекции
                        _kits.Remove(SelectedKit);

                        MessageBox.Show("Набор успешно удален!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);

                        CancelEdit();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось удалить набор!", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Набор не найден в базе данных!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (DbUpdateException ex)
            {
                // Ошибка внешнего ключа или другая ошибка БД
                MessageBox.Show($"Ошибка базы данных: {ex.InnerException?.Message ?? ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private bool CanDelete()
    {
        return SelectedKit != null;
    }

    public void Save()
    {
        if (_editingKit == null) return;

        if (!_service.ValidateInventory(_editingKit.InventoryNumber))
        {
            MessageBox.Show("Инвентарный номер не может быть пустым!", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!_service.ValidatePrice(_editingKit.Price))
        {
            MessageBox.Show("Стоимость не может быть отрицательной!", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            if (_editingKit.IsNew)
            {
                if (_db.Kits.Any(k => k.InventoryNumber == _editingKit.InventoryNumber))
                {
                    MessageBox.Show("Набор с таким инвентарным номером уже существует!",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _editingKit.CreatedAt = DateTime.UtcNow;
                _editingKit.UpdatedAt = DateTime.UtcNow;
                _db.Kits.Add(_editingKit);
                _db.SaveChanges();
                Load();

                MessageBox.Show("Набор успешно добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                if (_db.Kits.Any(k => k.InventoryNumber == _editingKit.InventoryNumber && k.KitId != _editingKit.KitId))
                {
                    MessageBox.Show("Набор с таким инвентарным номером уже существует!",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var existingKit = _db.Kits.Find(_editingKit.KitId);
                if (existingKit != null)
                {
                    existingKit.InventoryNumber = _editingKit.InventoryNumber;
                    existingKit.KitType = _editingKit.KitType;
                    existingKit.Price = _editingKit.Price;
                    existingKit.Location = _editingKit.Location;
                    existingKit.TeacherId = _editingKit.TeacherId;
                    existingKit.UpdatedAt = DateTime.UtcNow;

                    _db.Kits.Update(existingKit);
                    _db.SaveChanges();
                    Load();

                    MessageBox.Show("Набор успешно обновлен!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }

            CancelEdit();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения: {ex.Message}\n\n{ex.InnerException?.Message}",
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private bool CanSave()
    {
        return _editingKit != null &&
               !string.IsNullOrWhiteSpace(_editingKit.InventoryNumber) &&
               !string.IsNullOrWhiteSpace(_editingKit.KitType) &&
               _editingKit.Price >= 0 &&
               !string.IsNullOrWhiteSpace(_editingKit.Location);
    }

    public void CancelEdit()
    {
        if (_editingKit != null && _editingKit.IsNew && _kits.Contains(_editingKit))
        {
            _kits.Remove(_editingKit);
        }

        _editingKit = null;
        IsEditing = false;
        SelectedKit = null;

        Notify(nameof(EditInventoryNumber));
        Notify(nameof(EditKitType));
        Notify(nameof(EditPrice));
        Notify(nameof(EditLocation));
        Notify(nameof(EditTeacher));
    }

    private void StartEditing(ArduinoKit kit)
    {
        _editingKit = new ArduinoKit
        {
            KitId = kit.KitId,
            InventoryNumber = kit.InventoryNumber,
            KitType = kit.KitType,
            Price = kit.Price,
            Location = kit.Location,
            TeacherId = kit.TeacherId,
            IsNew = kit.IsNew,
            CreatedAt = kit.CreatedAt,
            UpdatedAt = kit.UpdatedAt,
            Teacher = kit.Teacher
        };

        IsEditing = true;

        Notify(nameof(EditInventoryNumber));
        Notify(nameof(EditKitType));
        Notify(nameof(EditPrice));
        Notify(nameof(EditLocation));
        Notify(nameof(EditTeacher));
    }

    public void Search()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            Load();
        }
        else
        {
            var result = _service.Search(_db.Kits.Include(x => x.Teacher).ToList(), SearchText);
            Kits = new ObservableCollection<ArduinoKit>(result);
            Notify(nameof(Kits));
        }
    }

    public void Sort()
    {
        if (!string.IsNullOrEmpty(SelectedSort) && Kits.Any())
        {
            var sorted = _service.Sort(Kits, SelectedSort);
            Kits = new ObservableCollection<ArduinoKit>(sorted);
            Notify(nameof(Kits));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Notify([CallerMemberName] string? property = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
    }
}