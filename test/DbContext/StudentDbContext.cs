using Microsoft.EntityFrameworkCore;
using test.Model;

public class StudentDbContext : DbContext
{
    public StudentDbContext(DbContextOptions<StudentDbContext> options)
        : base(options)
    {
    }

    public DbSet<StudentModel> StudentModels { get; set; } = null!;
    public DbSet<StudentProfile> StudentProfiles { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ================= STUDENT MODEL =================
        modelBuilder.Entity<StudentModel>(entity =>
        {
            entity.HasKey(s => s.Id);

            entity.Property(s => s.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(s => s.Email)
                  .HasMaxLength(150);

            entity.Property(s => s.Phone)
                  .HasMaxLength(15);
        });

        // ================= ONE-TO-ONE RELATION =================
        modelBuilder.Entity<StudentProfile>(entity =>
        {
            entity.HasKey(p => p.StudentId);

            entity.HasOne(p => p.Student)
                  .WithOne(s => s.StudentProfile)
                  .HasForeignKey<StudentProfile>(p => p.StudentId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.Property(p => p.Address)
                  .HasMaxLength(250);

            entity.Property(p => p.Bio)
                  .HasMaxLength(500);
        });

        // ================= USER MODEL =================
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.Property(u => u.Username)
                  .IsRequired()
                  .HasMaxLength(50);

            entity.Property(u => u.PasswordHash)
                  .IsRequired();

            entity.HasIndex(u => u.Username)
                  .IsUnique();  
        });
    }
}