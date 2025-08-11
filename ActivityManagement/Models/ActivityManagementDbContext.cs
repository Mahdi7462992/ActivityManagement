using ActivityManagement.Frameworks;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using ActivityManagement.Models.DomainModels;

namespace ActivityManagement.Models
{
    public class ActivityManagementDbContext : DbContext
    {
        public ActivityManagementDbContext(DbContextOptions<ActivityManagementDbContext> options) : base(options)
        {

        }

        #region [- OnModelCreating(ModelBuilder modelBuilder) -]
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            #region [- ApplyConfigurationsFromAssembly() -]
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            #endregion

            #region [- RegisterAllEntities() -]
            modelBuilder.RegisterAllEntities<IDbsetEntity>(typeof(IDbsetEntity).Assembly);
            #endregion

            base.OnModelCreating(modelBuilder);
        }
        #endregion

        public DbSet<Daily> Daily { get; set; }
    }
}
