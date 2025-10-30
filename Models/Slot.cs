using System.ComponentModel.DataAnnotations;

namespace OnlineVehicleParkingSystem.Models
{
    public class Slot
    {
        public int Id { get; set; }
        [Required]
        public string SlotNumber { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
}
