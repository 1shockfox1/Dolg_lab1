using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace la1b.Models;

public partial class BookContextContext : DbContext
{
    public BookContextContext()
    {
    }

    public BookContextContext(DbContextOptions<BookContextContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Author> Authors { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<Delivery> Deliveries { get; set; }

    public virtual DbSet<PublishingHouse> PublishingHouses { get; set; }

    public virtual DbSet<Purchase> Purchases { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Data Source=TeacherPC;Initial Catalog=BookContext;User ID=user8;Password=user8;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => e.CodeAuthor).HasName("PK__Authors__B66BEF267FDF6C71");

            entity.Property(e => e.CodeAuthor)
                .ValueGeneratedNever()
                .HasColumnName("Code_author");
            entity.Property(e => e.Birthday).HasColumnType("datetime");
            entity.Property(e => e.NameAuthor)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("name_author");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.CodeBook).HasName("PK__Books__62C119076F9F1595");

            entity.Property(e => e.CodeBook)
                .ValueGeneratedNever()
                .HasColumnName("Code_book");
            entity.Property(e => e.CodeAuthor).HasColumnName("Code_author");
            entity.Property(e => e.CodePublish).HasColumnName("Code_publish");
            entity.Property(e => e.TitleBook)
                .HasMaxLength(40)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Title_book");

            entity.HasOne(d => d.CodeAuthorNavigation).WithMany(p => p.Books)
                .HasForeignKey(d => d.CodeAuthor)
                .HasConstraintName("FK__Books__Code_auth__3C69FB99");

            entity.HasOne(d => d.CodePublishNavigation).WithMany(p => p.Books)
                .HasForeignKey(d => d.CodePublish)
                .HasConstraintName("FK__Books__Code_publ__3D5E1FD2");
        });

        modelBuilder.Entity<Delivery>(entity =>
        {
            entity.HasKey(e => e.CodeDelivery).HasName("PK__Deliveri__76AA043B14F35982");

            entity.Property(e => e.CodeDelivery)
                .ValueGeneratedNever()
                .HasColumnName("Code_delivery");
            entity.Property(e => e.Inn)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("INN");
            entity.Property(e => e.NameCompany)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Name_company");
            entity.Property(e => e.NameDelivery)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Name_delivery");
        });

        modelBuilder.Entity<PublishingHouse>(entity =>
        {
            entity.HasKey(e => e.CodePublish).HasName("PK__Publishi__565A668CC2706D0B");

            entity.ToTable("Publishing_house");

            entity.Property(e => e.CodePublish)
                .ValueGeneratedNever()
                .HasColumnName("Code_publish");
            entity.Property(e => e.City)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Publish)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Purchase>(entity =>
        {
            entity.HasKey(e => e.CodePurchase).HasName("PK__Purchase__9EAF55778F10B0BE");

            entity.Property(e => e.CodePurchase)
                .ValueGeneratedNever()
                .HasColumnName("Code_purchase");
            entity.Property(e => e.CodeBook).HasColumnName("Code_book");
            entity.Property(e => e.CodeDelivery).HasColumnName("Code_delivery");
            entity.Property(e => e.DateOrder)
                .HasColumnType("smalldatetime")
                .HasColumnName("Date_order");
            entity.Property(e => e.TypePurchase).HasColumnName("Type_purchase");

            entity.HasOne(d => d.CodeBookNavigation).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.CodeBook)
                .HasConstraintName("FK__Purchases__Code___45F365D3");

            entity.HasOne(d => d.CodeDeliveryNavigation).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.CodeDelivery)
                .HasConstraintName("FK__Purchases__Code___46E78A0C");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
