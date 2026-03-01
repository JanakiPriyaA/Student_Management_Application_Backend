using test.Model;

namespace test.Service
{
    public interface IService
    {
        Task<List<StudentModelDTO>> GetStudents();

        Task<StudentModelDTO> GetStudentById(int id);

        Task<StudentModelDTO> GetStudentByName(string name);

        Task<int> DeleteStudentByid(int id);

        Task<StudentModelDTO> AddStudent(StudentModelDTO student);

        Task<StudentModelDTO?> UpdateStudent(StudentModelDTO student);

        Task<string?> Login(LoginRequestDto dto);

        Task Register(RegisterRequestDto dto);
    }
}