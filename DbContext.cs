using API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

public class AppDbContext : DbContext
{
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Assistant> Assistants => Set<Assistant>();
    public DbSet<Dean> Deans => Set<Dean>();
    public DbSet<Curator> Curators => Set<Curator>();
    public DbSet<Head> Heads => Set<Head>();

    public DbSet<Faculty> Faculties => Set<Faculty>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Group> Groups => Set<Group>();

    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Lecture> Lectures => Set<Lecture>();
    public DbSet<Schedule> Schedules => Set<Schedule>();
    public DbSet<LectureRoom> LectureRooms => Set<LectureRoom>();

    public DbSet<GroupLecture> GroupLectures => Set<GroupLecture>();
    public DbSet<GroupCurator> GroupCurators => Set<GroupCurator>();

    private readonly IConfiguration _config;

    public AppDbContext()
    {
        _config = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var cs = _config.GetConnectionString("DefaultConnection");
        optionsBuilder.UseSqlServer(cs);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Faculty -> Department
        modelBuilder.Entity<Department>()
            .HasOne(d => d.Faculty)
            .WithMany(f => f.Departments)
            .HasForeignKey(d => d.FacultyId)
            .OnDelete(DeleteBehavior.Restrict);

        // Department -> Group
        modelBuilder.Entity<Group>()
            .HasOne(g => g.Department)
            .WithMany(d => d.Groups)
            .HasForeignKey(g => g.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Department -> Head (1:1)
        modelBuilder.Entity<Department>()
            .HasOne(d => d.Head)
            .WithMany()
            .HasForeignKey(d => d.HeadId)
            .OnDelete(DeleteBehavior.Restrict);

        // Lecture -> Subject
        modelBuilder.Entity<Lecture>()
            .HasOne(l => l.Subject)
            .WithMany()
            .HasForeignKey(l => l.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        // Lecture -> Teacher
        modelBuilder.Entity<Lecture>()
            .HasOne(l => l.Teacher)
            .WithMany(t => t.Lectures)
            .HasForeignKey(l => l.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        // Schedule -> Lecture
        modelBuilder.Entity<Schedule>()
            .HasOne(s => s.Lecture)
            .WithMany(l => l.Schedules)
            .HasForeignKey(s => s.LectureId)
            .OnDelete(DeleteBehavior.Restrict);

        // Schedule -> Room
        modelBuilder.Entity<Schedule>()
            .HasOne(s => s.LectureRoom)
            .WithMany(r => r.Schedules)
            .HasForeignKey(s => s.LectureRoomId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // MANY TO MANY FIX
        // =========================

        modelBuilder.Entity<GroupLecture>()
            .HasOne(gl => gl.Group)
            .WithMany(g => g.GroupLectures)
            .HasForeignKey(gl => gl.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GroupLecture>()
            .HasOne(gl => gl.Lecture)
            .WithMany(l => l.GroupLectures)
            .HasForeignKey(gl => gl.LectureId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GroupCurator>()
            .HasOne(gc => gc.Group)
            .WithMany(g => g.GroupCurators)
            .HasForeignKey(gc => gc.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GroupCurator>()
            .HasOne(gc => gc.Curator)
            .WithMany()
            .HasForeignKey(gc => gc.CuratorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}