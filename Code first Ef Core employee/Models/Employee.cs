using System.ComponentModel.DataAnnotations;

namespace Code_first_Ef_Core_employee.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="pls enter name")]
        public string? Name { get; set; }
        [Required(ErrorMessage ="pls enter emp deprt")]
        public string? Department { get; set; }
        [Required]
        [Range(10000,100000 ,ErrorMessage ="salary should be between 10000and 100000")]
        public decimal salary {  get; set; }

    }
}
