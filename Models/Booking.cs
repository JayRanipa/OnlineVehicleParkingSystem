using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineVehicleParkingSystem.Models
{
    public class Booking
    {
        public int Id { get; set; }
        [Required]
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        [Required]
        public int SlotId { get; set; }
        [ForeignKey("SlotId")]
        public Slot Slot { get; set; }
        [Required]
        public DateTime BookedAt { get; set; } = DateTime.Now;
    }
}
