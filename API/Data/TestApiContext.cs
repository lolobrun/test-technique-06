using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public sealed class TestApiContext : APIContext
    {
        public TestApiContext(DbContextOptions<APIContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        }
    }
}
