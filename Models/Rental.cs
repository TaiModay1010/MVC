using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Rental
{
    public int RentalID { get; set; }

    public int CustomerID { get; set; }
    public Customer Customer { get; set; }

    public DateTime RentalDate { get; set; } = DateTime.UtcNow;
    public DateTime? ReturnDate { get; set; }

    [StringLength(50)]
    public string Status { get; set; }

    public ICollection<RentalDetail> RentalDetails { get; set; }
}
