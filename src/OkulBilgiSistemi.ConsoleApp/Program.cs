using System;
using System.Collections.Generic;
using System.Text;
using OkulBilgiSistemi.Data;
using OkulBilgiSistemi.Data.Dtos;
using OkulBilgiSistemi.Data.Services;

namespace OkulBilgiSistemi.ConsoleApp
{
    internal class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.Title = "Okul Bilgi Sistemi";

            try
            {
                OkulDatabase.EnsureCreated();
                OpenMenu();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Veritabanı bağlantısı kurulamadı.");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
                Console.WriteLine();
                Console.WriteLine("App.config içindeki OkulEntities bağlantısını kendi SQL Server bilginize göre düzenleyebilirsiniz.");
                WaitForMenu();
            }
        }

        private static void OpenMenu()
        {
            while (true)
            {
                ClearScreen();
                Console.WriteLine("Okul Bilgi Sistemi");
                Console.WriteLine("==================");
                Console.WriteLine("1 - Öğrencileri listele");
                Console.WriteLine("2 - Bölümleri listele");
                Console.WriteLine("3 - Fakülteleri listele");
                Console.WriteLine("4 - Bölüme göre öğrencileri listele");
                Console.WriteLine("0 - Çıkış");
                Console.WriteLine();
                Console.Write("Seçiminiz: ");

                var choice = Console.ReadLine();

                if (choice == "0")
                {
                    return;
                }

                ClearScreen();

                using (var service = new OkulService())
                {
                    if (choice == "1")
                    {
                        PrintStudents(service.GetStudents());
                    }
                    else if (choice == "2")
                    {
                        PrintDepartments(service.GetDepartments());
                    }
                    else if (choice == "3")
                    {
                        PrintFaculties(service.GetFaculties());
                    }
                    else if (choice == "4")
                    {
                        PrintStudentsByDepartment(service);
                    }
                    else
                    {
                        Console.WriteLine("Geçersiz seçim.");
                    }
                }

                Console.WriteLine();
                Console.WriteLine("Menüye dönmek için bir tuşa basın.");
                WaitForMenu();
            }
        }

        private static void PrintFaculties(IEnumerable<FacultyDto> faculties)
        {
            Console.WriteLine("Fakülteler");
            Console.WriteLine("----------");
            Console.WriteLine("{0,-4} {1,-38} {2,-24} {3,-8} {4,-8}", "No", "Fakülte", "Dekan", "Kuruluş", "Bölüm");

            foreach (var faculty in faculties)
            {
                Console.WriteLine("{0,-4} {1,-38} {2,-24} {3,-8} {4,-8}", faculty.FacultyId, Short(faculty.Name, 36), Short(faculty.DeanName, 22), faculty.EstablishedYear, faculty.DepartmentCount);
            }
        }

        private static void PrintDepartments(IEnumerable<DepartmentDto> departments)
        {
            Console.WriteLine("Bölümler");
            Console.WriteLine("--------");
            Console.WriteLine("{0,-4} {1,-38} {2,-36} {3,-10} {4,-8}", "No", "Bölüm", "Fakülte", "Kontenjan", "Öğrenci");

            foreach (var department in departments)
            {
                Console.WriteLine("{0,-4} {1,-38} {2,-36} {3,-10} {4,-8}", department.DepartmentId, Short(department.Name, 36), Short(department.FacultyName, 34), department.Quota, department.StudentCount);
            }
        }

        private static void PrintStudents(IEnumerable<StudentDto> students)
        {
            Console.WriteLine("Öğrenciler");
            Console.WriteLine("----------");
            Console.WriteLine("{0,-10} {1,-24} {2,-36} {3,-26} {4,-8}", "Numara", "Ad Soyad", "Bölüm", "Fakülte", "Durum");

            foreach (var student in students)
            {
                Console.WriteLine("{0,-10} {1,-24} {2,-36} {3,-26} {4,-8}", student.StudentNumber, Short(student.FullName, 22), Short(student.DepartmentName, 34), Short(student.FacultyName, 24), student.Status);
            }
        }

        private static void PrintStudentsByDepartment(OkulService service)
        {
            var departments = service.GetDepartments();
            PrintDepartments(departments);
            Console.WriteLine();
            Console.Write("Bölüm numarası: ");
            var input = Console.ReadLine();

            if (!int.TryParse(input, out var departmentId))
            {
                Console.WriteLine("Bölüm numarası geçersiz.");
                return;
            }

            Console.WriteLine();
            PrintStudents(service.GetStudents(departmentId));
        }

        private static string Short(string value, int length)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "";
            }

            return value.Length <= length ? value : value.Substring(0, length - 1) + ".";
        }

        private static void ClearScreen()
        {
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }
        }

        private static void WaitForMenu()
        {
            if (!Console.IsInputRedirected)
            {
                Console.ReadKey();
            }
        }
    }
}
