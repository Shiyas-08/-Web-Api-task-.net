using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ZeroToApi.Models;

namespace ZeroToApi.Controllers
{
    [Route("employees")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private static List<Employee> employees = new List<Employee>()
        {
            new Employee(1, "Shiyas","IT", 65000),
            new Employee(2, "Shabeer","HR",70000),
            new Employee(3, "Ajnas","Finance", 70500)
        };

        [HttpGet("all")]
        public IEnumerable<Employee> GetProducts()
        {
            return employees;
        }

        //add product 
        [HttpPost]
        public ActionResult<Employee> Create(Employee newProduct)
        {
            employees.Add(newProduct);
            return Ok(newProduct);

        }
        [HttpPut("{id}")]
        public ActionResult<Employee> Update(int id,Employee updateProduct)
        {
            var product = employees.FirstOrDefault(p => p.Id == id);
            if (product == null){
                return NotFound("product not found");



            }
            else
            {

                product.Name = updateProduct.Name;
                product.Department = updateProduct.Department;

                product.Salary = updateProduct.Salary;

                return Ok(updateProduct);

            }


           
        }
        [HttpDelete("{id}")]
        public ActionResult DeleteEmployee(int id)
        {
            var emp = employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound("Employee Not Found");

            employees.Remove(emp);
            return Ok("Employee Deleted Successfully");
        }
    }
}
    

