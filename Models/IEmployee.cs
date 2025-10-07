namespace MVC_CRUD_Using_Collections.Models
{
    public interface IEmployee
    {
        public List<Employee> GetAll();

        public Employee GetById(int id);

        public void AddEmployee(Employee employee);

        public void UpdateEmployee(Employee employee);

        public void DeleteEmployee(int id);
    }
}
