using Entities;
using ServiceContracts;
using ServiceContracts.DTO;
using System.Linq;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;
using RepositoryContracts;

namespace Services
{
    public class CountriesAdderService : ICountriesAdderService
    {
        //private fild
        //private readonly List<Country> _countries;
        private readonly ICountriesRepository _countriesRepository;

        public CountriesAdderService(ICountriesRepository countriesRepository)
        {
            //_countries = new List<Country>();
            _countriesRepository = countriesRepository;
            
        }

        public async Task<CountryResponse> AddCountry(CountryAddRequest? countryAddRequest)
        {
            //Convert object from CountryAddRequest to Country type

            if (countryAddRequest == null)
            {
                throw new ArgumentNullException("Request body can not be null");
            }

            if (countryAddRequest.CountryName == null)
            {
                throw new ArgumentException("Country name can not be null");
            }

            //if(_db.Countries.Where(temp => temp.CountryName == countryAddRequest.CountryName).Count() > 0)
            //if(await _countriesRepository.Countries.CountAsync(temp => temp.CountryName == countryAddRequest.CountryName) > 0)
            //{
            //    throw new ArgumentException("Country with this name already exsits in list ");
            //}

            if (await _countriesRepository.GetCountryByCountryName(countryAddRequest.CountryName) != null)
            {
                throw new ArgumentException("Country with this name already exsits in list ");
            }

            Country country = countryAddRequest.ToCountry();

            //generate CountryId
            country.CountryID = Guid.NewGuid();

            //Add country object into _counties
            //_countriesRepository.Countries.Add(country);
            //await _countriesRepository.SaveChangesAsync();

            await _countriesRepository.AddCountry(country);
            return country.ToCountryResponse();

        }

        public async Task<int> UploadCountriesFromExcelFIle(IFormFile formFile)
        {
            MemoryStream memoryStream = new MemoryStream();
            await formFile.CopyToAsync(memoryStream);

            using (ExcelPackage excelPackage = new ExcelPackage(memoryStream))
            {
                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets["Countris"];
                int rowCount = worksheet.Dimension.Rows;
                int countriesInserted = 0;
                for(int i = 2; i <= rowCount; i++)
                {
                    string? cellValue = Convert.ToString( worksheet.Cells[i, 1].Value);

                    if (!string.IsNullOrEmpty(cellValue))
                    {
                        string? countryName = cellValue;
                        //if(_countriesRepository.Countries.Count(temp => temp.CountryName == countryName) == 0)
                        if(_countriesRepository.GetCountryByCountryName(countryName) == null)
                        {
                            Country country = new Country() { CountryName = countryName };
                            //_countriesRepository.Countries.Add(country);
                            //await _countriesRepository.SaveChangesAsync();
                            await _countriesRepository.AddCountry(country);
                            countriesInserted++;
                        }
                    }

                }
                return countriesInserted;
            }
        }
    }
}
