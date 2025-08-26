using System.ComponentModel.DataAnnotations;

namespace MVC_TagHelpers_DZ.Models
{
    public class ProductModel
    {
        public ProductModel()
        {
            Name = "Новый продукт";
            Price = 0.01m;
            Category = "Без категории";
            Description = string.Empty;
        }
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название продукта")]
        [StringLength(100, ErrorMessage = "Название не должно превышать 100 символов")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Укажите цену")]
        [Range(0.01, 100000, ErrorMessage = "Цена должна быть положительной и меньше 100 000")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Выберите категорию")]
        public string Category { get; set; }

        [StringLength(1000, ErrorMessage = "Описание не должно превышать 1000 символов")]
        public string? Description { get; set; }
    }
}
