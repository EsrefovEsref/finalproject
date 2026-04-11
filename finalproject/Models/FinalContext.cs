using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace finalproject.Models
{
    public partial class FinalContext : DbContext
    {
        public FinalContext()
        {
        }

        public FinalContext(DbContextOptions<FinalContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Baglama> Baglamas { get; set; }
        public virtual DbSet<Cargo> Cargos { get; set; }
        public virtual DbSet<Level> Levels { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Sebet> Sebets { get; set; }
        public virtual DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=DESKTOP-95KQ6G8\\SQLEXPRESS;Database=Final;Trusted_Connection=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "Cyrillic_General_CI_AS");

            modelBuilder.Entity<Baglama>(entity =>
            {
                entity.ToTable("Baglama");

                entity.Property(e => e.BaglamaColor).HasMaxLength(100);

                entity.HasOne(d => d.BaglamaCargo)
                    .WithMany(p => p.Baglamas)
                    .HasForeignKey(d => d.BaglamaCargoId)
                    .HasConstraintName("FK__Baglama__Baglama__59FA5E80");

                entity.HasOne(d => d.BaglamaProduct)
                    .WithMany(p => p.Baglamas)
                    .HasForeignKey(d => d.BaglamaProductId)
                    .HasConstraintName("FK__Baglama__Baglama__59063A47");

                entity.HasOne(d => d.BaglamaUser)
                    .WithMany(p => p.Baglamas)
                    .HasForeignKey(d => d.BaglamaUserId)
                    .HasConstraintName("FK__Baglama__Baglama__5AEE82B9");
            });

            modelBuilder.Entity<Cargo>(entity =>
            {
                entity.ToTable("Cargo");

                entity.Property(e => e.CargoDate).HasColumnType("datetime");

                entity.HasOne(d => d.CargoLevel)
                    .WithMany(p => p.Cargos)
                    .HasForeignKey(d => d.CargoLevelId)
                    .HasConstraintName("FK__Cargo__CargoLeve__5535A963");

                entity.HasOne(d => d.CargoUser)
                    .WithMany(p => p.Cargos)
                    .HasForeignKey(d => d.CargoUserId)
                    .HasConstraintName("FK__Cargo__CargoUser__5441852A");
            });

            modelBuilder.Entity<Level>(entity =>
            {
                entity.Property(e => e.LevelName).HasMaxLength(100);
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(e => e.ProductName).HasMaxLength(100);

                entity.Property(e => e.ProductPhoto).HasMaxLength(100);

                entity.Property(e => e.ProductText).HasMaxLength(100);

                entity.HasOne(d => d.ProductUser)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.ProductUserId)
                    .HasConstraintName("FK__Products__Produc__4BAC3F29");
            });

            modelBuilder.Entity<Sebet>(entity =>
            {
                entity.ToTable("Sebet");

                entity.Property(e => e.SebetColor).HasMaxLength(100);

                entity.HasOne(d => d.SebetProduct)
                    .WithMany(p => p.Sebets)
                    .HasForeignKey(d => d.SebetProductId)
                    .HasConstraintName("FK__Sebet__SebetProd__4E88ABD4");

                entity.HasOne(d => d.SebetUser)
                    .WithMany(p => p.Sebets)
                    .HasForeignKey(d => d.SebetUserId)
                    .HasConstraintName("FK__Sebet__SebetUser__4F7CD00D");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.UserName).HasMaxLength(100);

                entity.Property(e => e.UserNickname).HasMaxLength(100);

                entity.Property(e => e.UserPassword).HasMaxLength(100);

                entity.Property(e => e.UserRole).HasMaxLength(100);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
