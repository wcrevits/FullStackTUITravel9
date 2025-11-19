using Microsoft.EntityFrameworkCore;
using PartialView.Repositories;
using TUI_Travel9.Domain.Data;
using TUI_Travel9.Entities;
using TUI_Travel9.Repositories.Interfaces;
using TUI_Travel9.Services;
using TUI_Travel9.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<HotelDbContext>(options =>
   options.UseInMemoryDatabase("InMemoryDb")
);

builder.Services.AddScoped<IHotelService, HotelService>();
builder.Services.AddScoped<IHotelDAO, HotelDAO>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HotelDbContext>();

    if (!db.Hotels.Any())
    {
        db.Hotels.AddRange(

        new Hotel
            {
                Id = 1,
                NameHotel = "TUI Seaside Resort",
                City = "Oostende",
                Stars = 5,
                Score = 8.8,
                Benefit = "Ontbijt en diner inbegrepen & late check-out",
                ImagePath = "images/HotelEurope.jpg",
                Country = CountryType.Coast
            },
            new Hotel
            {
                Id = 2,
                NameHotel = "Beach & Spa Hotel",
                City = "Blankenberge",
                Stars = 4,
                Score = 7.9,
                Benefit = "Wellness, binnenzwembad en sauna",
                ImagePath = "images/ibisDeHaan_DeHaan.jpg",
                Country = CountryType.Coast
            },
            new Hotel
            {
                Id = 3,
                NameHotel = "Dune View Hotel",
                City = "De Panne",
                Stars = 4,
                Score = 8.5,
                Benefit = "Familiekamers, kinderanimatie & strandtoegang",
                ImagePath = "images/DomeinWesthoek_Oostduinkerke.jpg",
                Country = CountryType.Coast
            },
            new Hotel
            {
                Id = 4,
                NameHotel = "Sunny Coast Suites",
                City = "Knokke-Heist",
                Stars = 5,
                Score = 9.1,
                Benefit = "Suite met zeezicht, privéparking & ontbijt",
                ImagePath = "images/C-HotelsExcelsior_Middelkerke.jpg",
                Country = CountryType.Coast
            },

            new Hotel
            {
                Id = 5,
                NameHotel = "Ardennen Lodge",
                City = "La Roche-en-Ardenne",
                Stars = 4,
                Score = 8.4,
                Benefit = "Wellness, natuurwandelingen & avontuurlijke activiteiten",
                ImagePath = "images/HotelLeValDePoix_St-Hubert.jpg",
                Country = CountryType.Wallonia
            },
            new Hotel
            {
                Id = 6,
                NameHotel = "Forest Retreat Hotel",
                City = "Durbuy",
                Stars = 3,
                Score = 7.8,
                Benefit = "Rustige ligging in het bos & fietsverhuur",
                ImagePath = "images/HotelRadissonBluBalmoral_Spa.jpg",
                Country = CountryType.Wallonia
            },
            new Hotel
            {
                Id = 7,
                NameHotel = "River View Inn",
                City = "Bouillon",
                Stars = 3,
                Score = 8.0,
                Benefit = "Uitzicht op de Semois, ontbijt & kajakopties",
                ImagePath = "images/transparency_black_50p.png",
                Country = CountryType.Wallonia
            },
            new Hotel
            {
                Id = 8,
                NameHotel = "Chalet du Soleil",
                City = "Spa",
                Stars = 4,
                Score = 8.6,
                Benefit = "Gratis toegang tot thermen & lokale gastronomie",
                ImagePath = "images/HotelRadissonBluBalmoral_Spa.jpg",
                Country = CountryType.Wallonia
            }
        );

        db.SaveChanges();

    }
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
