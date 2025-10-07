namespace MVC_CRUD_Using_Collections.Models
{
    public class EmployeeRepository : IEmployee
    {
        List<Employee> _employees = new List<Employee>() {
        new Employee(){Id=1,Name="Dhanunjai",salary=100000},
        new Employee(){Id=2,Name="Mani",salary=100000}
        };

        public List<Employee> GetAll() => _employees;

        public Employee GetById(int id) => _employees.FirstOrDefault(e => e.Id == id);

        public void AddEmployee(Employee employee)
        {
            int id = _employees.Max(e => e.Id);
            employee.Id = id+1;
            _employees.Add(employee);
        }

        public void UpdateEmployee(Employee employee)
        {
            Employee e = GetById(employee.Id);

            if (e != null)
            {
                e.Name = employee.Name;
                e.salary = employee.salary;
            }
        }

        public void DeleteEmployee(int id) {
        Employee e = GetById(id);
            _employees.Remove(e);
        }




    }
}
