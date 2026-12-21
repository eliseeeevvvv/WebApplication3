namespace WebApplication3.Models
{
    public class Modul
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int State { get; set; } = 100;
        public int Energy { get; set; }
        public int Production { get; set; }
        public string Status { get; set; } = "Active";
    }
}
