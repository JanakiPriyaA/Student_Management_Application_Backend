using Microsoft.EntityFrameworkCore;
using test.Model;

namespace test.Repository
{
    public class CollegeRepository : IRepository
    {
        private readonly StudentDbContext _context;

        public CollegeRepository(StudentDbContext context)
        {
            _context = context;
        }

        // ================= LOGIN =================
        public async Task<User?> GetByUsername(string username)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        // ================= REGISTER =================
        public async Task AddUser(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        // ================= GET ALL =================
        public async Task<List<StudentModel>> GetAll()
        {
            return await _context.StudentModels
                .Include(s => s.StudentProfile)
                .ToListAsync();
        }

        // ================= GET BY ID =================
        public async Task<StudentModel?> GetById(int id)
        {
            return await _context.StudentModels
                .Include(s => s.StudentProfile)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        // ================= GET BY NAME =================
        public async Task<StudentModel?> GetByName(string name)
        {
            return await _context.StudentModels
                .Include(s => s.StudentProfile)
                .FirstOrDefaultAsync(s => s.Name == name);
        }

        // ================= ADD =================
        public async Task<StudentModelDTO> AddStudent(StudentModelDTO student)
        {
            var entity = new StudentModel
            {
                Name = student.Name,
                Age = student.Age,
                Email = student.Email,
                Phone = student.Phone,
                Cgpa = student.Cgpa,
                StudentProfile = new StudentProfile
                {
                    Address = student.Address,
                    Bio = student.Bio
                }
            };

            await _context.StudentModels.AddAsync(entity);
            await _context.SaveChangesAsync();

            return student;
        }

        // ================= DELETE =================
        public async Task<bool> DeleteStudent(int id)
        {
            var student = await _context.StudentModels
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return false;

            _context.StudentModels.Remove(student);
            await _context.SaveChangesAsync();

            return true;
        }

        // ================= UPDATE =================
        public async Task UpdateStudent(StudentModel student)
        {
            _context.StudentModels.Update(student);
            await _context.SaveChangesAsync();
        }

        // ================= EXISTS CHECK =================
        public async Task<bool> ExistsByName(string name)
        {
            return await _context.StudentModels
                .AnyAsync(s => s.Name == name);
        }
    }
}