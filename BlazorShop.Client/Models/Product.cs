using System.ComponentModel.DataAnnotations;

namespace BlazorShop.Client.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Название обязательно")]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "Цена должна быть больше нуля")]
        public decimal Price { get; set; }
        
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Категория обязательна")]
        public string Category { get; set; } = "Электроника";

        [Range(0, int.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
        public int InStock { get; set; } = 0;
    }
}
