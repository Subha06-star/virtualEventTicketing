using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace VirtualEventTicketingSystem.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = "";          // Matches existing controllers/views

        [StringLength(2000)]
        public string Description { get; set; } = "";    // Optional, for views

        [Required]
        public DateTime Date { get; set; }               // Matches existing controllers/views

        [Range(0, 9999)]
        public decimal Price { get; set; }

        [Range(0, 10000)]
        public int AvailableTickets { get; set; }

        [StringLength(100)]
        public string Category { get; set; } = "";       // Optional, can map to Category entity

        // ----------------------
        // Navigation properties
        // ----------------------
        public int? CategoryId { get; set; }            // Optional FK
        public Category? CategoryObj { get; set; }      // Optional EF relationship

        public ICollection<Purchase>? Purchases { get; set; } // Purchases for this event
    }
}

