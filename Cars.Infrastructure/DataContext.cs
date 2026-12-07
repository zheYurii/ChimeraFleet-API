using Microsoft.EntityFrameworkCore;
using Cars.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cars.Infrastructure;
public class DataContext : IdentityDbContext<AppUser, IdentityRole, string>
{
    public DataContext(DbContextOptions<DataContext> options) : base(options) { }
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<CarPhoto> CarPhotos => Set<CarPhoto>();
    public DbSet<Feature> Features => Set<Feature>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Car>()
            .HasMany(car => car.Features)
            .WithMany(feature => feature.Cars)
            .UsingEntity(join => join.ToTable("CarFeatures"));
    }
}
