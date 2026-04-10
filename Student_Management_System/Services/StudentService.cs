using Student_Management_System.Models;
using Student_Management_System.Repository;

namespace Student_Management_System.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public List<Student> GetAllStudents()
        {
            return _repository.GetAll();
        }

        public Student GetStudentById(int id)
        {
            return _repository.GetById(id);
        }

        public void AddStudent(Student student)
        {
            _repository.Add(student);
        }

        public void UpdateStudent(int id, Student student)
        {
            var existingStudent = _repository.GetById(id);

            //if (existingStudent == null)
            //    throw new Exception("Student not found");
            if (existingStudent == null)
                throw new KeyNotFoundException("Student not found");

            existingStudent.Name = student.Name;
            existingStudent.Email = student.Email;
            existingStudent.Age = student.Age;
            existingStudent.Course = student.Course;

            _repository.Update(existingStudent);
        }

        public void DeleteStudent(int id)
        {
            var student = _repository.GetById(id);

            if (student == null)
                throw new Exception("Student not found");

            _repository.Delete(student);
        }
    }
}