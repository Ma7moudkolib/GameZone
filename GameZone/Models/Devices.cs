namespace GameZone.Models
{
    public class Devices
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Icone { get; set; }
        public ICollection<GameDevice>? Games { get; set; } = new List<GameDevice>();
    }
}
