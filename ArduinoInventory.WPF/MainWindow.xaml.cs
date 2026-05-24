using ArduinoInventory.Data.Context;
using ArduinoInventory.WPF.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Windows;

namespace ArduinoInventory.WPF;

public partial class MainWindow : Window
{
    private readonly ApplicationDbContext _db;
    private readonly MainViewModel _vm;

    public MainWindow()
    {
        InitializeComponent();

        try
        {
            // Создаем контекст БД
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=arduino_inventory;Username=postgres;Password=1234");

            _db = new ApplicationDbContext(optionsBuilder.Options);

            _vm = new MainViewModel(_db);
            DataContext = _vm;

            // Обработчик закрытия окна
            this.Closing += (s, e) =>
            {
                _db?.Dispose();
            };
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка инициализации: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}