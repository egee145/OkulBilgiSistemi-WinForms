namespace OkulBilgiSistemi.Data.Models
{
    public partial class Student
    {
        public int StudentId { get; set; }
        public string StudentNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int DepartmentId { get; set; }
        public int RegistrationYear { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }
        public virtual Department Department { get; set; }
    }
}
