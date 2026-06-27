using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace CRUD.Models
{
    public class Employee
    {
        [Key]
        public int EMP_Id { get; set; }

        [Required]
        public string Emp_Name { get; set; } = string.Empty;

        [Required]
        public int Emp_Age { get; set; }

        [Required]
        public  string Emp_Gender { get; set; } = string.Empty;

        [Required]
        public DateTime Emp_DOJ { get; set; }

        [Required]
        public string Emp_Designation { get; set; } = string.Empty;

        [Required]
        public int Emp_Salery { get; set; }
        // Database me image ka naam/path save hoga
        public string? ImagePath { get; set; }

        // Upload ke liye
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
        public ICollection<Attendance>? Attendances { get; set; }
    }
}
