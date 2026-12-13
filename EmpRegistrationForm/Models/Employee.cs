//using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EmpRegistrationForm.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="First Name is Required")]
        public string FirstName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Last Name is Requeired")]
        public string LastName { get; set; } = string.Empty;
        [Required(ErrorMessage ="Email is Required")]
        [EmailAddress(ErrorMessage ="Enter Valid Email")]
        public string Email {  get; set; } = string.Empty;
        [Required(ErrorMessage = "Phone number is Required")]
        public string Phone { get; set; } = string.Empty;
        [Required(ErrorMessage ="Department is Required")]
        public string Department {  get; set; } = string.Empty;
        [Range(0, 10000000, ErrorMessage ="Enter Valid Salary")]

        [Precision(18,2)]
        public decimal Salary {  get; set; }

        [Required(ErrorMessage ="Joinjing Date is Required")]
        [DataType(DataType.Date)]
        public DateTime DateOfJoining { get; set; }
    }
}
