namespace EFCore
{
    public class Department
    {
        public int id { get; set; }
        public string Name { get; set; } = "";

        public ICollection<Employee>? Employee { get; set; }
    }
}