using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using OkulBilgiSistemi.Data.Dtos;
using OkulBilgiSistemi.Data.Models;

namespace OkulBilgiSistemi.Data.Services
{
    public sealed class OkulService : IDisposable
    {
        private readonly OkulContext context;

        public OkulService()
        {
            OkulDatabase.EnsureCreated();
            context = new OkulContext();
        }

        public List<FacultyDto> GetFaculties()
        {
            return context.Faculties
                .Include(f => f.Departments)
                .OrderBy(f => f.Name)
                .ToList()
                .Select(f => new FacultyDto
                {
                    FacultyId = f.FacultyId,
                    Name = f.Name,
                    DeanName = f.DeanName,
                    Phone = f.Phone,
                    Email = f.Email,
                    EstablishedYear = f.EstablishedYear,
                    DepartmentCount = f.Departments.Count
                })
                .ToList();
        }

        public List<DepartmentDto> GetDepartments()
        {
            return context.Departments
                .Include(d => d.Faculty)
                .Include(d => d.Students)
                .OrderBy(d => d.Faculty.Name)
                .ThenBy(d => d.Name)
                .ToList()
                .Select(d => new DepartmentDto
                {
                    DepartmentId = d.DepartmentId,
                    Name = d.Name,
                    FacultyId = d.FacultyId,
                    FacultyName = d.Faculty.Name,
                    Quota = d.Quota,
                    Phone = d.Phone,
                    StudentCount = d.Students.Count
                })
                .ToList();
        }

        public List<StudentDto> GetStudents(int? departmentId = null)
        {
            var query = context.Students
                .Include(s => s.Department.Faculty)
                .AsQueryable();

            if (departmentId.HasValue)
            {
                query = query.Where(s => s.DepartmentId == departmentId.Value);
            }

            return query
                .OrderBy(s => s.LastName)
                .ThenBy(s => s.FirstName)
                .ToList()
                .Select(s => new StudentDto
                {
                    StudentId = s.StudentId,
                    StudentNumber = s.StudentNumber,
                    FullName = s.FirstName + " " + s.LastName,
                    DepartmentName = s.Department.Name,
                    FacultyName = s.Department.Faculty.Name,
                    RegistrationYear = s.RegistrationYear,
                    Email = s.Email,
                    Status = s.Status
                })
                .ToList();
        }

        public OperationResult AddFaculty(FacultyInput input)
        {
            var name = Clean(input.Name);

            if (string.IsNullOrWhiteSpace(name))
            {
                return OperationResult.Fail("Fakülte adı boş bırakılamaz.");
            }

            if (context.Faculties.Any(f => f.Name == name))
            {
                return OperationResult.Fail("Bu fakülte zaten kayıtlı.");
            }

            var faculty = new Faculty
            {
                Name = name,
                DeanName = Clean(input.DeanName),
                Phone = Clean(input.Phone),
                Email = Clean(input.Email),
                EstablishedYear = input.EstablishedYear <= 0 ? DateTime.Now.Year : input.EstablishedYear
            };

            context.Faculties.Add(faculty);
            context.SaveChanges();
            return OperationResult.Ok("Fakülte başarıyla eklendi.");
        }

        public OperationResult AddDepartment(DepartmentInput input)
        {
            var name = Clean(input.Name);

            if (string.IsNullOrWhiteSpace(name))
            {
                return OperationResult.Fail("Bölüm adı boş bırakılamaz.");
            }

            if (!context.Faculties.Any(f => f.FacultyId == input.FacultyId))
            {
                return OperationResult.Fail("Geçerli bir fakülte seçiniz.");
            }

            if (context.Departments.Any(d => d.FacultyId == input.FacultyId && d.Name == name))
            {
                return OperationResult.Fail("Bu bölüm seçilen fakültede zaten kayıtlı.");
            }

            var department = new Department
            {
                Name = name,
                FacultyId = input.FacultyId,
                Quota = input.Quota < 0 ? 0 : input.Quota,
                Phone = Clean(input.Phone)
            };

            context.Departments.Add(department);
            context.SaveChanges();
            return OperationResult.Ok("Bölüm başarıyla eklendi.");
        }

        public void Dispose()
        {
            context.Dispose();
        }

        private static string Clean(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
