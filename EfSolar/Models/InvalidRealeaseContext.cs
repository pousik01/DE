using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EfSolar.Models;

public partial class InvalidRealeaseContext : DbContext
{
    public InvalidRealeaseContext()
    {
    }

    public InvalidRealeaseContext(DbContextOptions<InvalidRealeaseContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Order1> Orders1 { get; set; }

    public virtual DbSet<PostPoint> PostPoints { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<UserDatum> UserData { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-KHU8FFD;Database=invalid_realease;Trusted_Connection=true;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("order");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateDestination)
                .HasColumnType("datetime")
                .HasColumnName("date_destination");
            entity.Property(e => e.DateOrder)
                .HasColumnType("datetime")
                .HasColumnName("date_order");
            entity.Property(e => e.IdOrder).HasColumnName("id_order");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Patronomyc)
                .HasMaxLength(255)
                .HasColumnName("patronomyc");
            entity.Property(e => e.Status).HasMaxLength(255);
            entity.Property(e => e.Surname).HasMaxLength(255);

            entity.HasOne(d => d.IdOrderNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdOrder)
                .HasConstraintName("FK__order__id_order__4BAC3F29");

            entity.HasOne(d => d.PostPointNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.PostPoint)
                .HasConstraintName("FK__order__PostPoint__5070F446");
        });

        modelBuilder.Entity<Order1>(entity =>
        {
            entity.ToTable("Orders");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Article)
                .HasMaxLength(255)
                .HasColumnName("article");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            entity.HasOne(d => d.ArticleNavigation).WithMany(p => p.Order1s)
                .HasForeignKey(d => d.Article)
                .HasConstraintName("FK__Orders__article__5441852A");
        });

        modelBuilder.Entity<PostPoint>(entity =>
        {
            entity.ToTable("PostPoint");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.City)
                .HasMaxLength(255)
                .HasColumnName("city");
            entity.Property(e => e.Home).HasColumnName("home");
            entity.Property(e => e.Index).HasColumnName("index");
            entity.Property(e => e.Street)
                .HasMaxLength(255)
                .HasColumnName("street");
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.Артикул);

            entity.ToTable("Tovar");

            entity.Property(e => e.Артикул).HasMaxLength(255);
            entity.Property(e => e.ДействующаяСкидка).HasColumnName("Действующая скидка");
            entity.Property(e => e.ЕдиницаИзмерения)
                .HasMaxLength(255)
                .HasColumnName("Единица измерения");
            entity.Property(e => e.КатегорияТовара)
                .HasMaxLength(255)
                .HasColumnName("Категория товара");
            entity.Property(e => e.КолВоНаСкладе).HasColumnName("Кол-во на складе");
            entity.Property(e => e.НаименованиеТовара)
                .HasMaxLength(255)
                .HasColumnName("Наименование товара");
            entity.Property(e => e.ОписаниеТовара)
                .HasMaxLength(255)
                .HasColumnName("Описание товара");
            entity.Property(e => e.Поставщик).HasMaxLength(255);
            entity.Property(e => e.Производитель).HasMaxLength(255);
            entity.Property(e => e.Фото).HasMaxLength(255);
        });

        modelBuilder.Entity<UserDatum>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("user_data");

            entity.Property(e => e.Логин).HasMaxLength(255);
            entity.Property(e => e.Пароль).HasMaxLength(255);
            entity.Property(e => e.РольСотрудника)
                .HasMaxLength(255)
                .HasColumnName("Роль сотрудника");
            entity.Property(e => e.Фио)
                .HasMaxLength(255)
                .HasColumnName("ФИО");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
