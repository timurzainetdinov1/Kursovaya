using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp2.Models
{
    public class FilterCriteria
    {
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinRooms { get; set; }
        public int? MaxRooms { get; set; }
        public double? MinArea { get; set; }
        public double? MaxArea { get; set; }
        public string? District { get; set; }
        public string? City { get; set; }
        public string? HousingType { get; set; }
        public string SortBy { get; set; } = "Newest";
    }
}