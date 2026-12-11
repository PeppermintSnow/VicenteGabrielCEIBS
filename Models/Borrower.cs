using System.ComponentModel.DataAnnotations;

namespace InventoryMvcApp.Models;

public class Borrower
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(40)]
    [Display(Name = "ID Number")]
    public string IdNumber { get; set; } = string.Empty;

    public List<BorrowRecord> BorrowRecords { get; set; } = new();
}
