using System;

namespace VideoGameInventoryApp
{
    class VideoGame
    {
        public string Description { get; set; }
        public int Quantity { get; set; }
        public decimal Cost { get; set; }
        public string Platform { get; set; }
        public string Genre { get; set; }
        public int ReleaseYear { get; set; }
    }
}