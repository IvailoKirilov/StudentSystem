using Microsoft.EntityFrameworkCore;
using StudentSystem.Models;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Resource> Resources { get; set; }
    public DbSet<Homework> Homeworks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost,1433;Database=StudentSystemDb;User Id=sa;Password=Strong!Password123;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>()
            .HasMany(s => s.Courses)
            .WithMany(c => c.Students)
            .UsingEntity(join => join.ToTable("StudentCourses"));

        modelBuilder.Entity<Resource>()
            .HasOne(r => r.Course)
            .WithMany()
            .HasForeignKey(r => r.CourseId);

        modelBuilder.Entity<Homework>()
            .HasOne(h => h.Student)
            .WithMany(s => s.Homeworks)
            .HasForeignKey(h => h.StudentId);

        modelBuilder.Entity<Homework>()
            .HasOne(h => h.Course)
            .WithMany()
            .HasForeignKey(h => h.CourseId);

        base.OnModelCreating(modelBuilder);
    }
}
