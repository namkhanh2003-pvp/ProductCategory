using System.ComponentModel.DataAnnotations;

namespace ProductCategory.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required]
        public string? CategoryName { get; set; }
        //Navigation property - thuoc tinh dieu huong
        public List<Product>? Products { get; set; } // hoac co the su dung danh sach list<Product>
    }
}
