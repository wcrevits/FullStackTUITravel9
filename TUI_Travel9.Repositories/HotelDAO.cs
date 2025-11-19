using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TUI_Travel9.Domain.Data;
using TUI_Travel9.Entities;
using TUI_Travel9.Repositories.Interfaces;

namespace PartialView.Repositories
{
    public class HotelDAO : IHotelDAO
    {

        private readonly HotelDbContext _context;

        public HotelDAO(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Hotel>> GetAllHotelsAsync()
        {
            return await _context.Hotels.ToListAsync();
        }

        public async Task<IEnumerable<Hotel>> GetHotelsByCountryTypeAsync(CountryType? countrytype)
        {
            return await _context.Hotels.Where(h => h.Country == countrytype).ToListAsync();
        }
    }
}
