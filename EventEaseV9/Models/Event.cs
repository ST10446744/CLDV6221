using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;
namespace EventEaseV9.Models
{
    public class Event
    {
        public int EventId { get; set; }

        [Required]
        public string EventName { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string? ImageUrl { get; set; }
        public int? EventTypeId { get; set; }

        public EventType? EventType { get; set; }
        public ICollection<Booking>? Bookings { get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}