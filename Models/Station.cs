namespace WebApplication3.Models
{
    public class Station
    {
        public string Name { get; set; } = "SuperStation";
        public int Persons { get; set; } = 5;
        public int GameCycle { get; set; } = 0;
        public int Energy { get; set; } = 100;
        public int Oxygen { get; set; } = 60;
        public int Water { get; set; } = 60;
        public int Food { get; set; } = 60;
        public string Status { get; set; } = "Working";
    }
}
