using System.ComponentModel.DataAnnotations;

namespace Stock_Management_WEB_API_Code_First_Ass_7.Models
{
    public class Peripheral
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="name is mandatory ")]
        [StringLength(50,MinimumLength =2)]
        public string Name { get; set; }
        [StringLength(50, MinimumLength = 2)]
        public string Category { get; set; }
        [Required(ErrorMessage ="qnt is required !")]
        public int QuantityInStock { get; set; }
        [Required(ErrorMessage ="price is require !")]
        public decimal Price { get; set; }
        public DateTime AddedDate { get; set; }
    }
}
