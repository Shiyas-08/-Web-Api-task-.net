using System.ComponentModel.DataAnnotations;

namespace ZeroToApi.Models
{
    public class Employee
    {

        [Required(ErrorMessage ="ID IS REQUIRED")]
        public int Id { get; set; }
        [Required(ErrorMessage ="NAME IS REQUIRED")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Department is required")]
        public string Department { get; set; }


        [Range(1,2000000,ErrorMessage = "SALARY IS REQUIRED")] 

        public int Salary { get; set; }
        public Employee() { }


        public Employee(int id, string name,string department, int salary)
        {
            Id = id;
            Name = name;
            Department = department;
            Salary = salary;
        }
    }
}
