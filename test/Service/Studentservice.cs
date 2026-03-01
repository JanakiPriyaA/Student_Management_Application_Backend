using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using test.Exception;
using test.ExceptionHandler;
using test.Model;
using test.Repository;

namespace test.Service
{
    public class Studentservice : IService
    {
        public readonly IRepository _Repository;
        private readonly IConfiguration _config;

        public Studentservice(IRepository repository, IConfiguration config)
        {
            _Repository = repository;
            _config = config;
        }

        // ================= LOGIN =================
        public async Task<string?> Login(LoginRequestDto dto)
        {
            var user = await _Repository.GetByUsername(dto.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return null;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role ?? "User")
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]!)
            );

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(150),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // ================= REGISTER =================
        public async Task Register(RegisterRequestDto dto)
        {
            var existingUser = await _Repository.GetByUsername(dto.Username);

            if (existingUser != null)
                throw new ConflictException("User already exists");

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                Username = dto.Username,
                PasswordHash = passwordHash,
                Role = string.IsNullOrWhiteSpace(dto.Role) ? "User" : dto.Role
            };

            await _Repository.AddUser(user);
        }

        // ================= GET ALL =================
        public async Task<List<StudentModelDTO>> GetStudents()
        {
            var students = await _Repository.GetAll();

            return students.Select(item => new StudentModelDTO
            {
                Name = item.Name,
                Age = item.Age,
                Phone = item.Phone,
                Email = item.Email,
                Cgpa = item.Cgpa,
                Address = item.StudentProfile?.Address,
                Bio = item.StudentProfile?.Bio
            }).ToList();
        }

        // ================= GET BY ID =================
        public async Task<StudentModelDTO> GetStudentById(int id)
        {
            var student = await _Repository.GetById(id);

            if (student == null)
                throw new NotFoundException($"Student with id {id} not found");

            return new StudentModelDTO
            {
                Name = student.Name,
                Age = student.Age,
                Email = student.Email,
                Phone = student.Phone,
                Cgpa = student.Cgpa,
                Address = student.StudentProfile?.Address,
                Bio = student.StudentProfile?.Bio
            };
        }

        // ================= GET BY NAME =================
        public async Task<StudentModelDTO> GetStudentByName(string name)
        {
            var student = await _Repository.GetByName(name);

            if (student == null)
                throw new NotFoundException($"Student with name {name} not found");

            return new StudentModelDTO
            {
                Name = student.Name,
                Age = student.Age,
                Email = student.Email,
                Phone = student.Phone,
                Cgpa = student.Cgpa,
                Address = student.StudentProfile?.Address,
                Bio = student.StudentProfile?.Bio
            };
        }

        // ================= DELETE =================
        public async Task<int> DeleteStudentByid(int id)
        {
            var deleted = await _Repository.DeleteStudent(id);

            if (!deleted)
                throw new NotFoundException($"Student with id {id} not found");

            return 0;
        }

        // ================= ADD =================
        public async Task<StudentModelDTO> AddStudent(StudentModelDTO student)
        {
            var exists = await _Repository.ExistsByName(student.Name!);

            if (exists)
                throw new ConflictException("Student already exists");

            return await _Repository.AddStudent(student);
        }

        // ================= UPDATE =================
        public async Task<StudentModelDTO?> UpdateStudent(StudentModelDTO student)
        {
            if (student == null)
                return null;

            var existingStudent = await _Repository.GetByName(student.Name!);

            if (existingStudent == null)
                throw new NotFoundException("Student not found");

            existingStudent.Name = student.Name;
            existingStudent.Age = student.Age;
            existingStudent.Email = student.Email;
            existingStudent.Phone = student.Phone;
            existingStudent.Cgpa = student.Cgpa;

            await _Repository.UpdateStudent(existingStudent);

            return new StudentModelDTO
            {
                Name = existingStudent.Name,
                Age = existingStudent.Age,
                Email = existingStudent.Email,
                Phone = existingStudent.Phone,
                Cgpa = existingStudent.Cgpa,
                Address = existingStudent.StudentProfile?.Address,
                Bio = existingStudent.StudentProfile?.Bio
            };
        }
    }
}