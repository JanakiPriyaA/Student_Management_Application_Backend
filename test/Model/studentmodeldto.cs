using System.ComponentModel.DataAnnotations;
namespace test.Model
{
    public class StudentModelDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Range(1, 100)]
        public int Age { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
       [StringLength(10, ErrorMessage = "Mobile Number length can't be less or more than 10.")]
        public string? Phone { get; set; }
        public double? Cgpa { get; set; }

        public string? Address { get; set; }
        public string? Bio { get; set; }

    }
}
