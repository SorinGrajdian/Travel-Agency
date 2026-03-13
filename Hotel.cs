namespace LuxuryHotels.Models
{
    public class Hotel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public List<string> Features { get; set; } = new List<string>();
        public string Price { get; set; }
        public int Rating { get; set; }
        public string ImageUrl { get; set; }
    }
}
