using Entities;
using ServiceContracts;
using ServiceContracts.DTO;
using System.Linq;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;
using RepositoryContracts;

namespace Services
{
    public class CountriesGetterService : ICountriesGetterService
    {
        //private fild
        //private readonly List<Country> _countries;
        private readonly ICountriesRepository _countriesRepository;

        public CountriesGetterService(ICountriesRepository countriesRepository)
        {
            //_countries = new List<Country>();
            _countriesRepository = countriesRepository;
            
        }

       

        public async Task<List<CountryResponse>> GetAllCountries()
        {
            
            //var Countries = _db.Countries.Include(c => c.Persons).Select(country => country.ToCountryResponse()).ToList();
            //return await _countriesRepository.Countries.Include(c => c.Persons).Select(country=>country.ToCountryResponse()).ToListAsync();
            return (await _countriesRepository.GetAllCountries()).Select(country => country.ToCountryResponse()).ToList();
        }

        public async Task<CountryResponse?> GetCountryByCountryID(Guid? countryID)
        {
            if (countryID == null)
            {
                return null;
            }
            //Country? country = await _countriesRepository.Countries.FirstOrDefaultAsync(country => country.CountryID == countryID);
            Country? country = await _countriesRepository.GetCountryByCountryID(countryID.Value);
            if(country == null)
            {
                return null;
            }
            return country.ToCountryResponse();
        }

    }
}
