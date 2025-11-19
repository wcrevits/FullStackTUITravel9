using Microsoft.AspNetCore.Mvc;
using TUI_Travel9.Entities;
using TUI_Travel9.Services;
using TUI_Travel9.Services.Interfaces;
using TUI_Travel9.ViewModels;

namespace TUI_Travel9.Controllers
{
    public class HotelController : Controller
    {

        private readonly IHotelService _hotelservice;

        public HotelController(IHotelService hotelservice)
        {
            _hotelservice = hotelservice;
        }

        public async Task<IActionResult> Index(CountryType? countrytype)
        {
            try
            {

                IEnumerable<Hotel> hotels;
                if (countrytype is null)
                {
                    hotels = await _hotelservice.GetAllHotelsAsync();
                }
                else
                {
                    hotels = await _hotelservice.GetHotelsByCountryTypeAsync(countrytype);
                }

                if (hotels != null)
                {
                    List<HotelVM> hotelVMs = new List<HotelVM>();
                    foreach (var hotel in hotels)
                    {
                        var HotelVM = new HotelVM();
                        HotelVM.NameHotel = hotel.NameHotel;
                        HotelVM.City = hotel.City;
                        HotelVM.Stars = hotel.Stars;
                        HotelVM.Score = hotel.Score;
                        HotelVM.Benefit = hotel.Benefit;
                        HotelVM.ImagePath = hotel.ImagePath;
                        hotelVMs.Add(HotelVM);
                    }

                    return View(hotelVMs);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Er is een fout opgetreden bij het ophalen van de hotels: " + ex.Message);
                return View(new List<HotelVM>());
            }
            return View();
        }
    }
}
