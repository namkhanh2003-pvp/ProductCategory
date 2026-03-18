using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ProductCategory.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        [Required(ErrorMessage ="phai nhap ten san pham")]

        [StringLength(100)]// gioi han do dai cua ten san pham
        public string? ProductName { get; set; }
        [Range(0.01, 100000000, ErrorMessage = "Gia san pham phai lon hon 0 va nho 1000000000000000")]// gia san pham phai lon hon 0
        public decimal ProductPrice { get; set; }

        // Foreign key to Category - khoa ngoai
        [ForeignKey("Category")]
        // Thuoc tinh dieu huong - navigation property
        public int CategoryId { get; set; }


    }
}
