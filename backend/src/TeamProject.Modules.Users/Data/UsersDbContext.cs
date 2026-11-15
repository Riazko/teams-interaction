using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TeamProject.Modules.Users.Data.Entities;
using TeamProject.Modules.Users.Data.EntitiesConfiguration;
using TeamProject.Platform.Settings;

namespace TeamProject.Modules.Users.Data
{
    internal class UsersDbContext(IPostgresSettings postgresSettings, DbContextOptions<UsersDbContext> options) : DbContext(options)
    {
        /// <summary>
        /// Обычные пользователи (люди)
        /// </summary>
        public DbSet<UserEntity> Users { get; set; }

        /// <summary>
        /// Настроенные имперсонации пеользователей
        /// </summary>
        public DbSet<UserImpersonationEntity> UserImpersonations { get; set; }

        /// <summary>
        /// Системные пользователи (интеграционные клиенты)
        /// </summary>
        public DbSet<SystemUserEntity> SystemUsers { get; set; }

        // -------------------- overrides -------------------- //

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(postgresSettings.ConnectionString);

            if (postgresSettings.LogSqlQueries)
            {
                optionsBuilder.LogTo(x => Console.WriteLine($"{x}\n"), LogLevel.Information);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserEntityConfiguration());
            modelBuilder.ApplyConfiguration(new SystemUserEntityConfiguration());
            modelBuilder.ApplyConfiguration(new UserImpersonationEntityConfiguration());
        }
    }
}
