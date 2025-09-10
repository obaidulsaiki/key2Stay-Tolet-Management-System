using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyMvcApp.Models
{
    public class WishlistItem
    {
        [Key]
        public int Id { get; set; }

        // Foreign Key to the User
        [Required]
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        // Foreign Key to the Property
        [Required]
        public int PropertyId { get; set; }
        [ForeignKey("PropertyId")]
        public virtual Property Property { get; set; }

        // SeatId is now NULLABLE to allow wishlisting a whole property
        public int? SeatId { get; set; } 
        [ForeignKey("SeatId")]
        public virtual Seat Seat { get; set; }
    }
}

