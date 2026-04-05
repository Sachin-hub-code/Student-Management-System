using Demo.Data;
using Demo.Model;
using Microsoft.EntityFrameworkCore;

namespace Demo.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
            => await _context.Students.ToListAsync();

        public async Task<Student> GetByIdAsync(int id)
            => await _context.Students.FindAsync(id);

        public async Task AddAsync(Student student)
            => await _context.Students.AddAsync(student);

        public void Update(Student student)
            => _context.Students.Update(student);

        public void Delete(Student student)
            => _context.Students.Remove(student);

        public async Task SaveAsync()
            => await _context.SaveChangesAsync();
    }
}
