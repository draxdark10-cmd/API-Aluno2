using Microsoft.EntityFrameworkCore;
namespace WebApplication1.Data

{
    public class appDbContext:DbContext
    {
        public appDbContext(DbContextOptions<appDbContext> options):base(options) 
        {

        }
        public DbSet<Model.Aluno> Aluno { get; set; }
    }
}
