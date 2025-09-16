using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace gallery.Models;

public partial class GalleryDirectoryContext : DbContext
{
    public GalleryDirectoryContext()
    {
    }

    public GalleryDirectoryContext(DbContextOptions<GalleryDirectoryContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Exhibition> Exhibitions { get; set; }

    public virtual DbSet<Exposition> Expositions { get; set; }

    public virtual DbSet<Favorite> Favorites { get; set; }

    public virtual DbSet<Gallery> Galleries { get; set; }

    public virtual DbSet<Picture> Pictures { get; set; }

    public virtual DbSet<Ratingpicture> Ratingpictures { get; set; }

    public virtual DbSet<StorageOfPainting> StorageOfPaintings { get; set; }

    public virtual DbSet<UserAcc> UserAccs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=gallery-directory;Username=postgres;Password=JeyKe65");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Exhibition>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("exhibition_pkey");

            entity.ToTable("exhibition");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(100)
                .HasColumnName("address");
            entity.Property(e => e.DateFinish).HasColumnName("date_finish");
            entity.Property(e => e.DateStart).HasColumnName("date_start");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Exposition>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("exposition_pkey");

            entity.ToTable("exposition");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ExhibitionId).HasColumnName("exhibition_id");
            entity.Property(e => e.PictureId).HasColumnName("picture_id");
        });

        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("favorites_pkey");

            entity.ToTable("favorites");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PictureId).HasColumnName("picture_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        modelBuilder.Entity<Gallery>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("gallery_pkey");

            entity.ToTable("gallery");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(100)
                .HasColumnName("address");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(12)
                .HasColumnName("phone_number");
        });

        modelBuilder.Entity<Picture>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("picture_pkey");

            entity.ToTable("picture");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Author).HasColumnName("author");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.FilePath)
                .HasMaxLength(250)
                .HasColumnName("file_path");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Ratingpicture>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ratingpicture_pkey");

            entity.ToTable("ratingpicture");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdPicture).HasColumnName("id_picture");
            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.Rating).HasColumnName("rating");

            entity.HasOne(d => d.IdPictureNavigation).WithMany(p => p.Ratingpictures)
                .HasForeignKey(d => d.IdPicture)
                .HasConstraintName("ratingpicture_id_picture_fkey");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Ratingpictures)
                .HasForeignKey(d => d.IdUser)
                .HasConstraintName("ratingpicture_id_user_fkey");
        });

        modelBuilder.Entity<StorageOfPainting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("storage_of_paintings_pkey");

            entity.ToTable("storage_of_paintings");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.GalleryId).HasColumnName("gallery_id");
            entity.Property(e => e.PictureId).HasColumnName("picture_id");

            entity.HasOne(d => d.Picture).WithMany(p => p.StorageOfPaintings)
                .HasForeignKey(d => d.PictureId)
                .HasConstraintName("storage_of_paintings_picture_id_fkey");
        });

        modelBuilder.Entity<UserAcc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_acc_pkey");

            entity.ToTable("user_acc");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.Login)
                .HasMaxLength(100)
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .HasColumnName("password");
            entity.Property(e => e.RoleUser).HasColumnName("role_user");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
