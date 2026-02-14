using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using MusicApi.Models;


namespace MusicApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<MusicEntry> MusicEntries { get; set; }
    public DbSet<User> Users { get; set; }
}
