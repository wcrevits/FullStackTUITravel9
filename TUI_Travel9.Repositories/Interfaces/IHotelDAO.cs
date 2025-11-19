using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TUI_Travel9.Entities;

namespace TUI_Travel9.Repositories.Interfaces
{
    public interface IHotelDAO
    {
        Task<IEnumerable<Hotel>> GetAllHotelsAsync();
        Task<IEnumerable<Hotel>> GetHotelsByCountryTypeAsync(CountryType? countrytype);
    }
}
