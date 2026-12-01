using System;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagerApp_2.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; } = string.Empty;

        [Range(1, 1000000)]
        public decimal Salary { get; set; }

        // NEW BUSINESS LOGIC FOR TESTING
        public decimal CalculateAnnualBonus()
        {
            if(Salary < 0)
            {
                throw new ArgumentException("Salary cannot be negative.");
            }

            // BONUS IS 10% OF THE SALARY
            return Salary * 0.10m;
        }

    }
}