using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using TaskFlow.Domain.Models;
using TaskFlow.Infrastructure.Services;

namespace TaskFlow.Infrastructure.Data;

public class TaskFlowDbContext : DbContext
{
    public TaskFlowDbContext(DbContextOptions<TaskFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<Organization> Organizations { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<ProjectMember> ProjectMembers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Organization>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.HasIndex(o => o.TenantId)
                  .IsUnique();

            entity.Property(o => o.Name)
                  .IsRequired();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.HasAlternateKey(u => u.UserId);

            entity.HasOne<Organization>()
                  .WithMany()
                  .HasForeignKey(u => u.TenantId)
                  .HasPrincipalKey(o => o.TenantId)
                  .OnDelete(DeleteBehavior.Restrict); 
        });

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(up => up.UserId);

            entity.Property(up => up.FirstName)
                  .IsRequired();

            entity.Property(up => up.LastName)
                  .IsRequired();

            entity.Property(up => up.Email)
                  .IsRequired();

            entity.HasOne<User>()
                  .WithOne()
                  .HasForeignKey<UserProfile>(up => up.UserId)
                  .HasPrincipalKey<User>(u => u.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(ur => ur.UserId);

            entity.Property(ur => ur.Role)
                  .IsRequired();

            entity.HasOne<User>()
                  .WithOne()
                  .HasForeignKey<UserRole>(ur => ur.UserId)
                  .HasPrincipalKey<User>(u => u.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                  .IsRequired();

            entity.HasOne<Organization>()
                  .WithMany()
                  .HasForeignKey(p => p.TenantId)
                  .HasPrincipalKey(o => o.TenantId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProjectMember>(entity =>
        {
            entity.HasKey(pm => pm.Id);

            entity.HasOne<Project>()
                  .WithMany()
                  .HasForeignKey(pm => pm.ProjectId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<User>()
                  .WithMany()
                  .HasForeignKey(pm => pm.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(pm => new { pm.ProjectId, pm.UserId })
                  .IsUnique();
        });
    }
}
