using Microsoft.EntityFrameworkCore;
using EasterBunnyPrizeCentralWebApi.Model;

namespace EasterBunnyPrizeCentralWebApi.Repository;

public class PrizeCentralDbContext(DbContextOptions<PrizeCentralDbContext> options) : DbContext(options)
{
    public DbSet<Prize> Prizes { get; set; }
    public DbSet<Participant> Participants { get; set; }
}