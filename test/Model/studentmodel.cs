using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace test.Model
{
    [Table("StudentModel")]
    public class StudentModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 100)]
        public int Age { get; set; }

        [EmailAddress]
        [MaxLength(150)]
        public string? Email { get; set; }

        [MaxLength(15)]
        public string? Phone { get; set; }

        [Range(0, 10)]
        public double? Cgpa { get; set; }

        public StudentProfile? StudentProfile { get; set; }
    }

    [Table("StudentProfile")]
    public class StudentProfile
    {
        [Key]
        public int StudentId { get; set; }

        [MaxLength(250)]
        public string? Address { get; set; }

        [MaxLength(500)]
        public string? Bio { get; set; }

        [ForeignKey("StudentId")]
        public StudentModel? Student { get; set; }
    }

}

