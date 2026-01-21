using System.ComponentModel.DataAnnotations;

namespace FeaneSim.ViewModels.FoodViewModels
{
    public class FoodUpdateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(128)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(512)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public IFormFile Image { get; set; } = null!;
        [Required, Range(0, 100)]
        public decimal Price { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}
