using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArduinoInventory.Core.Models;

/// <summary>
/// Набор Arduino.
/// </summary>
public class ArduinoKit
{
    public int KitId { get; set; }

    public string InventoryNumber { get; set; } = "";

    public string KitType { get; set; } = "";

    public decimal Price { get; set; }

    public string Location { get; set; } = "";

    public int TeacherId { get; set; }

    public Teacher? Teacher { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Признак новой записи (не маппится в БД)
    /// </summary>
    [NotMapped]
    public bool IsNew { get; set; }
}