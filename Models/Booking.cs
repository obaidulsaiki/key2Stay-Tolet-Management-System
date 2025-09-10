using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyMvcApp.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        // Link to the User who made the booking
        [Required]
        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;

        // Link to the Property
        [Required]
        public int PropertyId { get; set; }
        public virtual Property Property { get; set; } = null!;

        // Link to the specific Seat being booked (nullable for Family properties)
        public int? SeatId { get; set; }
        public virtual Seat? Seat { get; set; }

        [Required]
        [Display(Name = "Booking Date")]
        public DateTime BookingDate { get; set; } = DateTime.UtcNow;

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        [Display(Name = "Amount Paid")]
        public decimal AmountPaid { get; set; }
    }
}

