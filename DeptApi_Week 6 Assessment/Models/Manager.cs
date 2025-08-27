using System.ComponentModel.DataAnnotations;

namespace DepartmentApi.models
{
    public class Manager
    {
        [Key]
        public int ManagerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public ICollection<Department>? Departments { get; set; }

    }
}