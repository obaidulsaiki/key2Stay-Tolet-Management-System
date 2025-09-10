using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyMvcApp.Models
{
    public class Seat
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Seat Identifier")]
        public string SeatNumber { get; set; } // e.g., "Bed 1", "Room A - Bed 2"

        [Required]
        [Display(Name = "Price (per month)")]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }

        public string Description { get; set; }

        [Display(Name = "Is Available?")]
        public bool IsAvailable { get; set; } = true; // Default to available

        // Foreign key for Property
        [Required]
        [Display(Name = "Property")]
        public int PropertyId { get; set; }

        // Navigation property
        public virtual Property Property { get; set; }
    }
}
