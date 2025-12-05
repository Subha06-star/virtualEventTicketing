using System;
using System.ComponentModel.DataAnnotations;

namespace VirtualEventTicketingSystem.Models
{
    public class Purchase
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string GuestName { get; set; } = "";

        [Required]
        [EmailAddress]
        public string GuestEmail { get; set; } = "";

        [Required]
        public int EventId { get; set; }

        public Event Event { get; set; } = null!;  // Navigation property to Event

        [Range(1, 1000)]
        public int Quantity { get; set; }

        [Range(0, 999999)]
        public decimal TotalAmount { get; set; }   // Used in AnalyticsController

        public DateTime PurchaseDate { get; set; } = DateTime.Now;
    }
}
