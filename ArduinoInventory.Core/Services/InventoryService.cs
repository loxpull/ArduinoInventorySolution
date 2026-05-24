using ArduinoInventory.Core.Models;

namespace ArduinoInventory.Core.Services;

/// <summary>
/// Бизнес-логика системы.
/// </summary>
public class InventoryService
{
    /// <summary>
    /// Проверка стоимости.
    /// </summary>
    public bool ValidatePrice(
        decimal price)
    {
        return price >= 0;
    }

    /// <summary>
    /// Проверка инвентарного номера.
    /// </summary>
    public bool ValidateInventory(
        string inventory)
    {
        return !string
            .IsNullOrWhiteSpace(
                inventory);
    }

    /// <summary>
    /// Поиск.
    /// </summary>
    public IEnumerable<ArduinoKit>
        Search(
            IEnumerable<ArduinoKit> kits,
            string text)
    {
        if (
            string
            .IsNullOrWhiteSpace(
                text))
        {
            return kits;
        }

        text =
            text
            .ToLower();

        return kits
            .Where(
                x =>

                x.InventoryNumber
                .ToLower()
                .Contains(text)

                ||

                x.Location
                .ToLower()
                .Contains(text)

                ||

                x.KitType
                .ToLower()
                .Contains(text)

                ||

                (
                    x.Teacher != null

                    &&

                    x.Teacher
                    .FullName
                    .ToLower()
                    .Contains(text)
                ));
    }

    /// <summary>
    /// Сортировка.
    /// </summary>
    public IEnumerable<ArduinoKit>
        Sort(
            IEnumerable<ArduinoKit> kits,
            string field)
    {
        return field switch
        {
            "ФИО"
                =>
                kits.OrderBy(
                    x =>
                    x.Teacher!
                    .FullName),

            "Инвентарный номер"
                =>
                kits.OrderBy(
                    x =>
                    x.InventoryNumber),

            "Тип"
                =>
                kits.OrderBy(
                    x =>
                    x.KitType),

            "Стоимость"
                =>
                kits.OrderBy(
                    x =>
                    x.Price),

            "Расположение"
                =>
                kits.OrderBy(
                    x =>
                    x.Location),

            _
                =>
                kits
        };
    }

    /// <summary>
    /// Общая стоимость.
    /// </summary>
    public decimal TotalPrice(
        IEnumerable<ArduinoKit> kits)
    {
        return kits.Sum(
            x =>
            x.Price);
    }
}