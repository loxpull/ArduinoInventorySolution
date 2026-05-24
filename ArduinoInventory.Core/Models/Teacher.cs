using System;

namespace ArduinoInventory.Core.Models;

/// <summary>
/// Преподаватель.
/// </summary>
public class Teacher
{
    /// <summary>
    /// Идентификатор.
    /// </summary>
    public int TeacherId { get; set; }

    /// <summary>
    /// ФИО.
    /// </summary>
    public string FullName { get; set; } = "";

    /// <summary>
    /// Кабинет.
    /// </summary>
    public string Classroom { get; set; } = "";

    /// <summary>
    /// Рабочий день.
    /// </summary>
    public string WorkDay { get; set; } = "";

    /// <summary>
    /// Дата создания.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Наборы преподавателя.
    /// </summary>
    public ICollection<ArduinoKit> Kits { get; set; } = new List<ArduinoKit>();
}