using Secure_File_Transfer.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.IO.Compression;

namespace Secure_File_Transfer.Infrastructure.Persistence 
{

    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            :base(options) { }

        public required DbSet<UserEntity> Users { get; set; }
        public required DbSet<FileEntity> Files { get; set; }
        public required DbSet<FileShareEntity> FileShares { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserEntity>(entity =>
            {
                entity.HasKey(u => u.UserID);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(255);
                entity.Property(u => u.PasswordHash).IsRequired();
            });

            modelBuilder.Entity<FileEntity>(entity =>
            {
                entity.HasKey(f => f.FileId);
                entity.Property(f => f.Filename).IsRequired().HasMaxLength(255);
                entity.Property(f => f.Path).IsRequired();
                entity.Property(f => f.ContentType).IsRequired().HasMaxLength(100);
                entity.Property(f => f.FileHash).IsRequired();

                entity.HasOne(f => f.Owner)
                        .WithMany(u => u.Files)
                        .HasForeignKey(f => f.OwnerId)
                        .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<FileShareEntity>(entity =>
            {
                entity.HasKey(fs => fs.FileShareId);
                entity.Property(fs => fs.SharedByEmail).IsRequired().HasMaxLength(255);

                entity.HasOne(fs => fs.File)
                        .WithMany(f => f.Shares)
                        .HasForeignKey(fs => fs.FileId)
                        .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(fs => fs.SharedByUser)
                    .WithMany(u => u.SharedFiles)
                    .HasForeignKey(fs => fs.FileShareId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}