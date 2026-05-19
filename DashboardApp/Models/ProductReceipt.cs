using System;
using System.Collections.Generic;

namespace DashboardApp.Models;

public partial class ProductReceipt
{
    public int Id { get; set; }

    public int ReceiptId { get; set; }

    public int ProductId { get; set; }

    public int FridgeId { get; set; }

    public int Quanitity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice 
    {
        get
        {
            return Quanitity * UnitPrice;
        }
    
    }

    public virtual Fridge Fridge { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual Receipt Receipt { get; set; } = null!;


}
