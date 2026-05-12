using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DataLayer;

public partial class NewsDbContext : DbContext
{
    public NewsDbContext()
    {
    }

    public NewsDbContext(DbContextOptions<NewsDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<News> News { get; set; }

    public virtual DbSet<NewsGroup> NewsGroups { get; set; }

    public virtual DbSet<NewsTag> NewsTags { get; set; }

    public virtual DbSet<SelectedNewsGroup> SelectedNewsGroups { get; set; }

    public virtual DbSet<SiteVisit> SiteVisits { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("data source=INTEC;initial catalog=News_DB;integrated security=True;MultipleActiveResultSets=True;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.Property(e => e.CommentId).HasColumnName("CommentID");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.NewsId).HasColumnName("NewsID");
            entity.Property(e => e.Text).HasMaxLength(350);

            entity.HasOne(d => d.News).WithMany(p => p.Comments)
                .HasForeignKey(d => d.NewsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Comments_News");
        });

        modelBuilder.Entity<News>(entity =>
        {
            entity.Property(e => e.NewsId).HasColumnName("NewsID");
            entity.Property(e => e.CreatDate).HasColumnType("datetime");
            entity.Property(e => e.ImageName).HasMaxLength(100);
            entity.Property(e => e.NewsTitle).HasMaxLength(250);
            entity.Property(e => e.ShortDescription).HasMaxLength(390);
        });

        modelBuilder.Entity<NewsGroup>(entity =>
        {
            entity.HasKey(e => e.GroupId);

            entity.ToTable("NewsGroup");

            entity.Property(e => e.GroupId).HasColumnName("GroupID");
            entity.Property(e => e.GroupName).HasMaxLength(150);
        });

        modelBuilder.Entity<NewsTag>(entity =>
        {
            entity.HasKey(e => e.TagId);

            entity.ToTable("NewsTag");

            entity.Property(e => e.TagId).HasColumnName("TagID");
            entity.Property(e => e.NewsId).HasColumnName("NewsID");
            entity.Property(e => e.Tag).HasMaxLength(50);

            entity.HasOne(d => d.News).WithMany(p => p.NewsTags)
                .HasForeignKey(d => d.NewsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NewsTag_News");
        });

        modelBuilder.Entity<SelectedNewsGroup>(entity =>
        {
            entity.HasKey(e => e.SngId);

            entity.ToTable("SelectedNewsGroup");

            entity.Property(e => e.SngId).HasColumnName("SNG_ID");
            entity.Property(e => e.GroupId).HasColumnName("GroupID");
            entity.Property(e => e.NewsId).HasColumnName("NewsID");

            entity.HasOne(d => d.Group).WithMany(p => p.SelectedNewsGroups)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SelectedNewsGroup_NewsGroup");

            entity.HasOne(d => d.News).WithMany(p => p.SelectedNewsGroups)
                .HasForeignKey(d => d.NewsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SelectedNewsGroup_News");
        });

        modelBuilder.Entity<SiteVisit>(entity =>
        {
            entity.HasKey(e => e.VisitId);

            entity.ToTable("SiteVisit");

            entity.Property(e => e.VisitId).HasColumnName("VisitID");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.Ip)
                .HasMaxLength(150)
                .HasColumnName("IP");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Email).HasMaxLength(250);
            entity.Property(e => e.FullName).HasMaxLength(250);
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.PhoneNumber).HasMaxLength(250);
            entity.Property(e => e.UserId)
                .ValueGeneratedOnAdd()
                .HasColumnName("UserID");
            entity.Property(e => e.UserName).HasMaxLength(250);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
