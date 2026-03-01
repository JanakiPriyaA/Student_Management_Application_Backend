using test.Model;

namespace test.Repository
{
    public interface IRepository
    {
        Task<List<StudentModel>> GetAll();

        Task<StudentModel?> GetById(int id);

        Task<StudentModel?> GetByName(string name);

        Task<StudentModelDTO> AddStudent(StudentModelDTO student);

        Task<bool> DeleteStudent(int id);

        Task UpdateStudent(StudentModel student);

        Task<User?> GetByUsername(string username);

        Task AddUser(User user);

        Task<bool> ExistsByName(string name);
    }
}