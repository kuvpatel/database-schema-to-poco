using System.ComponentModel.DataAnnotations;


namespace Schema_to_POCO.Application.DTOs.Category
{
    public class CategoryRequest
    {
        [Required]
        [MaxLength(50)]
        public string CategoryName { get; set; } = string.Empty;
    }
}
