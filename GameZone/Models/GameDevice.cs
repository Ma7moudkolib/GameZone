using System.ComponentModel.DataAnnotations.Schema;

namespace GameZone.Models
{
    public class GameDevice
    {
        [ForeignKey(nameof(Game))]
        public int GamesId { get; set; }
        [ForeignKey(nameof(Devices))]
        public int DeviceId { get; set; }
        public Game Game { get; set; }
        public Devices Devices { get; set; }
    }
}
