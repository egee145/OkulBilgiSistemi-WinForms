using System.Collections.Generic;

namespace OkulBilgiSistemi.Data.Models
{
    public partial class Faculty
    {
        public Faculty()
        {
            Departments = new HashSet<Department>();
        }

        public int FacultyId { get; set; }
        public string Name { get; set; }
        public string DeanName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int EstablishedYear { get; set; }
        public virtual ICollection<Department> Departments { get; set; }
    }
}
