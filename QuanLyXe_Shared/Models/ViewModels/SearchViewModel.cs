using QuanLyDoAn_Shared.Models;
using System.ComponentModel.DataAnnotations;

namespace QuanLyDoAn_Shared.Models.ViewModels
{
    public class SearchViewModel
    {
        [Display(Name = "Search")]
        public string? Query { get; set; }

        public List<Item> Items { get; set; } = new();
        public List<Package> Packages { get; set; } = new();
    }
}