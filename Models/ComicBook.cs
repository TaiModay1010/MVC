using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class ComicBook
{
    public int ComicBookID { get; set; }

    [Required, StringLength(255)]
    public string Title { get; set; }

    [StringLength(255)]
    public string Author { get; set; }

    [Required]
    public decimal PricePerDay { get; set; }

    public ICollection<RentalDetail> RentalDetails { get; set; }
}
