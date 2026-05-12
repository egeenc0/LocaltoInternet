using Microsoft.EntityFrameworkCore;
using LocalToInternetAPI.Models;

namespace LocalToInternetAPI.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Entry> Entries => Set<Entry>();
}
