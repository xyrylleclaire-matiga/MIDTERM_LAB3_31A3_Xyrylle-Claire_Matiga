using StudentMvcApp.Entities.DTOs;
using StudentMvcApp.Data.Models;

namespace StudentMvcApp.Services
{
    public class StudentService : IStudentService
    {
        private readonly StudentDbContext _context;

        public StudentService(StudentDbContext context)
        {
            _context = context;
        }

        public List<StudentDto> GetAll()
        {
            var students = _context.Students.Select(s => new StudentDto
            {
                Id = s.Id,
                Name = s.Name,
                Age = s.Age,
                Course = s.Course
            }).ToList();

            return students;
        }

        public StudentDto GetById(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return null;
            }

            return new StudentDto
            {
                Id = student.Id,
                Name = student.Name,
                Age = student.Age,
                Course = student.Course
            };
        }

        public void Add(StudentDto studentDto)
        {
            var student = new Student
            {
                Name = studentDto.Name,
                Age = studentDto.Age,
                Course = studentDto.Course
            };
            _context.Students.Add(student);
            _context.SaveChanges();
        }

        public void Update(StudentDto studentDto)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == studentDto.Id);
            if (student != null)
            {
                student.Name = studentDto.Name;
                student.Age = studentDto.Age;
                student.Course = studentDto.Course;
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
        }
    }
}