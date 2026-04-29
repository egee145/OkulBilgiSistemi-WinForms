namespace OkulBilgiSistemi.Data.Dtos
{
    public class DepartmentDto
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public int FacultyId { get; set; }
        public string FacultyName { get; set; }
        public int Quota { get; set; }
        public string Phone { get; set; }
        public int StudentCount { get; set; }
    }
}
