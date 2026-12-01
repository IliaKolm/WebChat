using Microsoft.EntityFrameworkCore;
using WebChat.Models;

namespace WebChat.Data;

public class MyAplicationContext : DbContext
{
    public DbSet<MessageModel> Messages { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlite("Data Source=Chat.db");
    }
}
