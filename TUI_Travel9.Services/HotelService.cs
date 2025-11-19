using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TUI_Travel9.Entities;
using TUI_Travel9.Repositories.Interfaces;
using TUI_Travel9.Services.Interfaces;

namespace TUI_Travel9.Services
{
    public class HotelService : IHotelService
    {
        private readonly IHotelDAO _HotelDAO;

        public HotelService(IHotelDAO hotelDAO)
        {
            _HotelDAO = hotelDAO;
        }

        public async Task<IEnumerable<Hotel>> GetAllHotelsAsync()
        {
            return await _HotelDAO.GetAllHotelsAsync();
        }

        public async Task<IEnumerable<Hotel>> GetHotelsByCountryTypeAsync(CountryType? countrytype)
        {
            return await _HotelDAO.GetHotelsByCountryTypeAsync(countrytype);
        }
    }
}
