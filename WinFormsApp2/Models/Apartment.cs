using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp2.Models
{
    public class Apartment
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Rooms { get; set; }
        public double Area { get; set; }
        public string Description { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public string OwnerContact { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public Image? Image { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Views { get; set; }
        public string HousingType { get; set; } = string.Empty;
        public string Coordinates { get; set; } = string.Empty;
        public bool IsFavorite { get; set; }
        public int OwnerId { get; set; }

        public string ShortDescription => $"{Rooms}-комн., {Area} м², {District}";
    }
}