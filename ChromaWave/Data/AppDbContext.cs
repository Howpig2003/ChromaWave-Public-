using System;
using System.Collections.Generic;
using ChromaWave.Models;
using Microsoft.EntityFrameworkCore;

namespace ChromaWave.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Map> Maps { get; set; }

    public virtual DbSet<SiteStatistic> SiteStatistics { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserMapActive> UserMapActives { get; set; }

    public virtual DbSet<UserMapBestScore> UserMapBestScores { get; set; }

    public virtual DbSet<UserMapDislike> UserMapDislikes { get; set; }

    public virtual DbSet<UserMapLike> UserMapLikes { get; set; }

    public virtual DbSet<UserMapSolved> UserMapSolveds { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlite("Name=DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Map>(entity =>
        {
            entity.ToTable("maps");

            entity.HasIndex(e => e.LayoutSignature, "IX_maps_layout_signature").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AbandonedCount).HasColumnName("abandoned_count");
            entity.Property(e => e.AuthorId).HasColumnName("author_id");
            entity.Property(e => e.BestSolveProcessJson).HasColumnName("best_solve_process_json");
            entity.Property(e => e.BestSolveStep)
                .HasDefaultValue(1)
                .HasColumnName("best_solve_step");
            entity.Property(e => e.ContentJson).HasColumnName("content_json");
            entity.Property(e => e.CreateTime)
                .HasColumnType("DATE")
                .HasColumnName("create_time");
            entity.Property(e => e.DislikeCount).HasColumnName("dislike_count");
            entity.Property(e => e.LayoutSignature).HasColumnName("layout_signature");
            entity.Property(e => e.LikeCount).HasColumnName("like_count");
            entity.Property(e => e.Name)
                .HasColumnType("VARCHAR")
                .HasColumnName("name");
            entity.Property(e => e.Size)
                .HasDefaultValue(10)
                .HasColumnName("size");
            entity.Property(e => e.SolveProcessJson).HasColumnName("solve_process_json");
            entity.Property(e => e.SolvedCount).HasColumnName("solved_count");
            entity.Property(e => e.StandardStep)
                .HasDefaultValue(1)
                .HasColumnName("standard_step");
            entity.Property(e => e.TargetColor)
                .HasDefaultValue("red")
                .HasColumnType("VARCHAR")
                .HasColumnName("target_color");

            entity.HasOne(d => d.Author).WithMany(p => p.Maps).HasForeignKey(d => d.AuthorId);
        });

        modelBuilder.Entity<SiteStatistic>(entity =>
        {
            entity.ToTable("site_statistics");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.MapsAbandonedCount).HasColumnName("maps_abandoned_count");
            entity.Property(e => e.MapsSolvedCount).HasColumnName("maps_solved_count");
            entity.Property(e => e.MapsUploadedCount).HasColumnName("maps_uploaded_count");
            entity.Property(e => e.TotalRegistrations).HasColumnName("total_registrations");
            entity.Property(e => e.TotalVisits).HasColumnName("total_visits");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");

            entity.HasIndex(e => e.RefreshToken, "IX_users_refresh_token").IsUnique();

            entity.HasIndex(e => e.UserName, "IX_users_user_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AbandonedMapCount).HasColumnName("abandoned_map_count");
            entity.Property(e => e.ActiveMapCount).HasColumnName("active_map_count");
            entity.Property(e => e.BestSolvedMapsCount).HasColumnName("best_solved_maps_count");
            entity.Property(e => e.CreateTime)
                .HasColumnType("DATE")
                .HasColumnName("create_time");
            entity.Property(e => e.DislikeCount).HasColumnName("dislike_count");
            entity.Property(e => e.DisplayName)
                .HasColumnType("VARCHAR")
                .HasColumnName("display_name");
            entity.Property(e => e.LastLoginTime)
                .HasColumnType("DATETIME")
                .HasColumnName("last_login_time");
            entity.Property(e => e.LikeCount).HasColumnName("like_count");
            entity.Property(e => e.PasswordHash)
                .HasColumnType("VARCHAR")
                .HasColumnName("password_hash");
            entity.Property(e => e.PasswordSalt)
                .HasColumnType("VARCHAR")
                .HasColumnName("password_salt");
            entity.Property(e => e.RefreshToken).HasColumnName("refresh_token");
            entity.Property(e => e.RefreshTokenExpiresAt)
                .HasColumnType("DATETIME")
                .HasColumnName("refresh_token_expires_at");
            entity.Property(e => e.SolvedMapCount).HasColumnName("solved_map_count");
            entity.Property(e => e.UserName)
                .HasColumnType("VARCHAR")
                .HasColumnName("user_name");
        });

        modelBuilder.Entity<UserMapActive>(entity =>
        {
            entity.ToTable("user_map_active");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MapId).HasColumnName("map_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Map).WithMany(p => p.UserMapActives).HasForeignKey(d => d.MapId);

            entity.HasOne(d => d.User).WithMany(p => p.UserMapActives).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserMapBestScore>(entity =>
        {
            entity.ToTable("user_map_best_score");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MapId).HasColumnName("map_id");
            entity.Property(e => e.Step).HasColumnName("step");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Map).WithMany(p => p.UserMapBestScores).HasForeignKey(d => d.MapId);

            entity.HasOne(d => d.User).WithMany(p => p.UserMapBestScores).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserMapDislike>(entity =>
        {
            entity.ToTable("user_map_dislikes");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MapId).HasColumnName("map_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Map).WithMany(p => p.UserMapDislikes).HasForeignKey(d => d.MapId);

            entity.HasOne(d => d.User).WithMany(p => p.UserMapDislikes).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserMapLike>(entity =>
        {
            entity.ToTable("user_map_likes");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MapId).HasColumnName("map_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Map).WithMany(p => p.UserMapLikes).HasForeignKey(d => d.MapId);

            entity.HasOne(d => d.User).WithMany(p => p.UserMapLikes).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserMapSolved>(entity =>
        {
            entity.ToTable("user_map_solved");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MapId).HasColumnName("map_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Map).WithMany(p => p.UserMapSolveds).HasForeignKey(d => d.MapId);

            entity.HasOne(d => d.User).WithMany(p => p.UserMapSolveds).HasForeignKey(d => d.UserId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
