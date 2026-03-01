using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using test.Model;
using test.Service;

namespace test.Controllers
{
    [Route("students")]
    [ApiController]
    public class Test1Controller : ControllerBase
    {
        private readonly IService _service;

        public Test1Controller(IService service)
        {
            _service = service;
        }

        // ================= REGISTER =================
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
        {
            await _service.Register(dto);
            return Ok(new { message = "User registered successfully" });
        }

        // ================= LOGIN =================
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            var token = await _service.Login(dto);

            if (token == null)
                return Unauthorized(new { message = "Invalid credentials" });

            return Ok(new LoginResponseDto { Token = token });
        }

        // ================= GET ALL =================
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Student,Admin")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult> DisplayAllstudents()
        {
            var students = await _service.GetStudents();

            if (students == null || !students.Any())
                return NoContent();

            return Ok(students);
        }

        // ================= GET BY ID =================
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Student,Admin")]
        [HttpGet("{id:int:min(1)}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<StudentModelDTO>> GetStudentsById(int id)
        {
            var student = await _service.GetStudentById(id);
            return Ok(student);
        }

        // ================= GET BY NAME =================
       [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles ="Student,Admin")]
        [HttpGet]
        [Route("{name}", Name = "bynameredirect")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<StudentModelDTO>> GetStudentsByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest();

            var student = await _service.GetStudentByName(name);
            return Ok(student);
        }


        // ================= DELETE =================
       [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpDelete("{id:int:min(1)}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteStudentById(int id)
        {
            await _service.DeleteStudentByid(id);
            return NoContent();
        }

        // ================= ADD =================
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StudentModelDTO))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddStudent([FromBody] StudentModelDTO student)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var addedStudent = await _service.AddStudent(student);

            return Ok(addedStudent);
        }

        // ================= UPDATE =================
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Student")]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateStudent([FromBody] StudentModelDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var update_student = await _service.UpdateStudent(model);

            if (update_student == null)
                return NotFound();

            return Ok(update_student);
        }
    }
}