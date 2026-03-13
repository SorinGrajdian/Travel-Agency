using LuxuryHotels.Models;

namespace LuxuryHotels.Services
{
    public class HotelService
    {
        public List<Hotel> GetHotels()
        {
            return new List<Hotel>
            {
                new Hotel
                {
                    Id = 1,
                    Name = "Grace Santorini",
                    Location = "Santorini, Greece",
                    Description = "Luxurious cliff-top hotel with infinity pools and stunning Aegean views.",
                    Features = new List<string> { "Infinity Pool", "Spa", "Fine Dining" },
                    Price = "From €800/night",
                    Rating = 5,
                    ImageUrl = "/images/santorini.jpg"
                },
                new Hotel
                {
                    Id = 2,
                    Name = "Belmond Sanctuary Lodge",
                    Location = "Machu Picchu, Peru",
                    Description = "The only hotel located at the entrance to Machu Picchu.",
                    Features = new List<string> { "Mountain View", "Gourmet Restaurant", "Spa" },
                    Price = "From $1,000/night",
                    Rating = 5,
                    ImageUrl = "/images/machu.jpg"
                },
                new Hotel
                {
                    Id = 3,
                    Name = "Four Seasons Resort Bali",
                    Location = "Bali, Indonesia",
                    Description = "Luxury villas with private pools overlooking the jungle.",
                    Features = new List<string> { "Private Pool", "Yoga Classes", "Beach Access" },
                    Price = "From $750/night",
                    Rating = 5,
                    ImageUrl = "/images/bali.jpg"
                }
            };
        }
    }
}
