using Microsoft.EntityFrameworkCore;
using IMClient.Cache.CacheModel;
using System.IO;

namespace IMClient.Cache
{
    public class IMClientDbContext : DbContext
    {
        public DbSet<FriendCache> FriendCache { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // 数据存储在%TEMP%目录下
            string tempPath = Path.GetTempPath();
            string dbPath = Path.Combine(tempPath, "imclient.db");

            // 确保目录存在
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 创建联合唯一索引
            modelBuilder.Entity<FriendCache>()
                .HasIndex(f => new { f.UserId, f.FriendId })
                .IsUnique();
        }
    }
}