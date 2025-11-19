using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TUI_Travel9.Entities;

namespace TUI_Travel9.Domain.Data
{
    public class HotelDbContext : DbContext
    {
        public HotelDbContext(DbContextOptions<HotelDbContext> options) : base(options)
        {
        }

        public DbSet<Hotel> Hotels { get; set; }
    }
}