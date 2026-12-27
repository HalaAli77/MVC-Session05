using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Data;

public class GymDbContext : DbContext
{
    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) { }

    public DbSet<Member> Members => Set<Member>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<GymSession> Sessions => Set<GymSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Membership>()
            .HasOne(m => m.Member).WithMany(m => m.Memberships)
            .HasForeignKey(m => m.MemberId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Membership>()
            .HasOne(m => m.Plan).WithMany(p => p.Memberships)
            .HasForeignKey(m => m.PlanId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GymSession>()
            .HasOne(s => s.Trainer).WithMany(t => t.Sessions)
            .HasForeignKey(s => s.TrainerId).OnDelete(DeleteBehavior.Restrict);
    }
}
