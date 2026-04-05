using Demo.Model;

namespace Demo.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllStudents();
        Task<Student> GetStudentById(int id);
        Task<Student> CreateStudent(Student student);
        Task<bool> UpdateStudent(int id, Student student);
        Task<bool> DeleteStudent(int id);
    }
}
