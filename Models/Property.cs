using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyMvcApp.Models // Or your project's model namespace
{
    public class Property
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Property Name is required.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required.")]
        [Range(1, 1000000, ErrorMessage = "Price must be a positive number.")]
        [Column(TypeName = "decimal(10, 2)")]
        [Display(Name = "Price (per month)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Image URL is required.")]
        [Url(ErrorMessage = "Please enter a valid URL.")]
        [Display(Name = "Image URL")]
        public string ImageUrl { get; set; } = string.Empty;
        
        [Required]
        public int OwnerId { get; set; }

        // --- THIS NAVIGATION PROPERTY IS REQUIRED ---
        // It allows Entity Framework to link an OwnerId to a User object.
        [ForeignKey("OwnerId")]
        public virtual User User { get; set; } = null!;
        // --- END OF REQUIRED SECTION ---
        [Required(ErrorMessage = "Category is required.")]
        public string Category { get; set; } = "Bachelor"; // "Bachelor", "Family", "Sublet", "Hostel"
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public virtual List<Seat> Seats { get; set; } = new List<Seat>();
        public virtual List<Booking> Bookings { get; set; } = new List<Booking>();
    }
}

