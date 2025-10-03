using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Customer
{
    public int CustomerID { get; set; }

    [Required, StringLength(255)]
    public string FullName { get; set; }

    [Required, StringLength(15)]
    public string PhoneNumber { get; set; }

    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

    public ICollection<Rental> Rentals { get; set; }
}
