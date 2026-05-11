using Microsoft.EntityFrameworkCore;
using TrafficAI.API.Models;

namespace TrafficAI.API.Data
{
    public class TrafficDbContext : DbContext
    {
        public TrafficDbContext(DbContextOptions<TrafficDbContext> options)
            : base(options)
        {
        }

        public DbSet<TrafficData> TrafficDatas { get; set; }
    }
}