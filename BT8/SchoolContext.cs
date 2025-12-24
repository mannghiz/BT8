using System.Data.Entity;

namespace BT8
{
    public class SchoolContext : DbContext
    {
        // Tên "SchoolContext" phải khớp hoàn toàn với App.config
        public SchoolContext() : base("name=SchoolContext") { }
        public DbSet<Student> Students { get; set; }
    }
}