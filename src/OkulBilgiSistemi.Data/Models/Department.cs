using System.Collections.Generic;

namespace OkulBilgiSistemi.Data.Models
{
    public partial class Department
    {
        public Department()
        {
            Students = new HashSet<Student>();
        }

        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public int FacultyId { get; set; }
        public int Quota { get; set; }
        public string Phone { get; set; }
        public virtual Faculty Faculty { get; set; }
        public virtual ICollection<Student> Students { get; set; }
    }
}
