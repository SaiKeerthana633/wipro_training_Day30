using EFCore;

namespace EFCore
{
    public class Employee
    {
        public int id { get; set; }
        public int Departmentid { get; set; }
        public String Name { get; set; } = "";
        public string Designation { get; set; } = "";
        public Department? Department { get; set; }
    }
}