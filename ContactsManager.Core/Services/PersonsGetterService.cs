
using CsvHelper;
using CsvHelper.Configuration;
using Entities;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using RepositoryContracts;
using Serilog;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using Services.Helpers;
using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Threading.Tasks;
using SerilogTimings;
using Exceptions;

namespace Services
{
    public class PersonsGetterService : IPersonsGetterService
    {
        //private readonly List<Person> _persons;
        //private readonly ApplicationDbContext _db;
        private readonly IPersonsRepository _personsRepository;
        //private readonly ICountriesService _countriesService;

        private readonly ILogger<PersonsGetterService> _logger;

        private readonly IDiagnosticContext _diagnosticContext;
        //public PersonsService(ApplicationDbContext personsDbContext, ICountriesService countriesService)
        public PersonsGetterService(IPersonsRepository personsRepositroy, ILogger<PersonsGetterService> logger, IDiagnosticContext diagnosticContext)
        {
            //_persons = new List<Person>();
            _personsRepository = personsRepositroy;
            //_countriesService = new CountriesService();
            //_countriesService = countriesService;

            _logger = logger;
            _diagnosticContext = diagnosticContext;
        }

        //private PersonResponse ConvertPersonToPersonResponse(Person person)
        //{


        //    PersonResponse personResponse = person.ToPersonResponse();
        //    //personResponse.Country = _countriesService.GetCountryByCountryID(personResponse.CountryID)?.CountryName;
        //    personResponse.Country = person.Country?.CountryName;
        //    return personResponse;
        //}


        //made virtual to allow overriding in derived class for OCP principle (this is inheritenc method, alredy did interface method)
        public virtual async Task<List<PersonResponse>> GetAllPersons()
        {
            _logger.LogInformation("GetAllPersons of PersonsService");
            //var person = await _personsRepository.Persons.Include("Country").ToListAsync();
            var person = await _personsRepository.GetAllPersons();
            //SELECT * FROM Persons
            //return _db.Persons.Include("Country").ToList().Select((person)=> ConvertPersonToPersonResponse(person)).ToList();
            return person.Select((person)=> person.ToPersonResponse()).ToList();

            //using stored procedure
            //return _db.sp_GetAllPersons().Select((person)=> ConvertPersonToPersonResponse(person)).ToList();


        }

        public virtual async Task<PersonResponse?> GetPersonByPersonID(Guid? PersonId)
        {
            if(PersonId == null)
            {
                return null;
            }
            //Person? person = await _personsRepository.Persons.Include("Country").FirstOrDefaultAsync(person => person.PersonID == PersonId);
            Person? person = await _personsRepository.GetPersonByPersonID(PersonId.Value);
            if (person == null)
            {
                return null;
            }
            //return ConvertPersonToPersonResponse(person);
            return person.ToPersonResponse();
        }

        public virtual async Task<List<PersonResponse>> GetFilteredPersons(string? searchBy, string? searchString)
        {
            //List<PersonResponse> allPersons = await GetAllPersons();
            //List<PersonResponse> matchingPersons = allPersons;

            //if (string.IsNullOrEmpty(searchBy) && string.IsNullOrEmpty(searchString))
            //{
            //    return matchingPersons;
            //}

            //switch (searchBy)
            //{
            //    case nameof(Person.PersonName):
            //        matchingPersons = allPersons.Where(temp => (!string.IsNullOrEmpty(temp.PersonName) ? temp.PersonName.Contains(searchString, StringComparison.OrdinalIgnoreCase) : true)).ToList();
            //        break;
            //    case nameof(Person.Email):
            //        matchingPersons = allPersons.Where(temp => (!string.IsNullOrEmpty(temp.Email) ? temp.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase) : true)).ToList();
            //        break;
            //    case nameof(Person.DateOfBirth):
            //        matchingPersons = allPersons.Where(temp => (temp.DateOfBirth != null ? temp.DateOfBirth.Value.ToString("dd MMMM yyyy").Contains(searchBy, StringComparison.OrdinalIgnoreCase) : true)).ToList();
            //        break;
            //    case nameof(Person.Gender):
            //        matchingPersons = allPersons.Where(temp => (!string.IsNullOrEmpty(temp.Gender) ? temp.Gender.Contains(searchString, StringComparison.OrdinalIgnoreCase) : true)).ToList();
            //        break;
            //    case nameof(Person.CountryID):
            //        matchingPersons = allPersons.Where(temp => (!string.IsNullOrEmpty(temp.Country) ? temp.Country.Contains(searchString, StringComparison.OrdinalIgnoreCase) : true)).ToList();
            //        break;
            //    case nameof(Person.Address):
            //        matchingPersons = allPersons.Where(temp => (!string.IsNullOrEmpty(temp.Address) ? temp.Address.Contains(searchString, StringComparison.OrdinalIgnoreCase) : true)).ToList();
            //        break;
            //    default: matchingPersons = allPersons; break;
            //}

            _logger.LogInformation("GetFilteredPersons of PersonsService");

            List<Person>? persons =null;

            using (Operation.Time("Time for filtered Persons from database"))
            {

                persons = searchBy switch
                {
                    nameof(Person.PersonName) => await _personsRepository.GetFilteredPersons(temp => temp.PersonName!.Contains(searchString!)),

                    nameof(Person.Email) => await _personsRepository.GetFilteredPersons(temp => temp.Email!.Contains(searchString!)),

                    nameof(Person.DateOfBirth) => await _personsRepository.GetFilteredPersons(temp => temp.DateOfBirth!.Value.ToString("dd MMMM yyyy").Contains(searchBy)),

                    nameof(Person.Gender) => await _personsRepository.GetFilteredPersons(temp => temp.Gender!.Contains(searchString!)),

                    nameof(Person.CountryID) => await _personsRepository.GetFilteredPersons(temp => temp.Country!.CountryName!.Contains(searchString!)),

                    nameof(Person.Address) => await _personsRepository.GetFilteredPersons(temp => temp.Address!.Contains(searchString!)),

                    _ => await _personsRepository.GetAllPersons()
                };
            }
            //adding property in serilog seq loggs
            _diagnosticContext.Set("Persons", persons);

            return persons.Select(temp => temp.ToPersonResponse()).ToList();
        }

        public virtual async Task<MemoryStream> GetPersonsCSV()
        {
            MemoryStream memoryStream = new MemoryStream();
            StreamWriter streamWriter = new StreamWriter(memoryStream);

            CsvConfiguration csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture);

            //CsvWriter csvWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture,leaveOpen:true);
            CsvWriter csvWriter = new CsvWriter(streamWriter, csvConfiguration);

            //csvWriter.WriteHeader<PersonResponse>();
            //PerosnID,PersonName ...

            csvWriter.WriteField(nameof(PersonResponse.PersonName));
            csvWriter.WriteField(nameof(PersonResponse.Email));
            csvWriter.WriteField(nameof(PersonResponse.DateOfBirth));
            csvWriter.WriteField(nameof(PersonResponse.Age));
            csvWriter.WriteField(nameof(PersonResponse.Gender));
            csvWriter.WriteField(nameof(PersonResponse.Country));
            csvWriter.WriteField(nameof(PersonResponse.Address));
            //PersonName,Email,DateOfBirth,Age,Gender,Country,Address

            csvWriter.NextRecord();

            //List<Person> persons = await _personsRepository.Persons.Include("Country").ToListAsync();
            //List<PersonResponse> personsResponse = persons.Select(temp => temp.ToPersonResponse()).ToList();
            List<PersonResponse> personsResponse = await GetAllPersons();

            foreach (PersonResponse personResponse in personsResponse)
            {
                csvWriter.WriteField(personResponse.PersonName);
                csvWriter.WriteField(personResponse.Email);
                csvWriter.WriteField(personResponse.DateOfBirth?.ToString("dd MMMM yyyy"));
                csvWriter.WriteField(personResponse.Age);
                csvWriter.WriteField(personResponse.Gender);
                csvWriter.WriteField(personResponse.Country);
                csvWriter.WriteField(personResponse.Address);
                csvWriter.NextRecord();
                csvWriter.Flush();
            }

            //await csvWriter.WriteRecordsAsync(persons);

            memoryStream.Position = 0;
            return memoryStream;
        }

        public virtual async Task<MemoryStream> GetPersonsExcel()
        {
            MemoryStream memoryStream = new MemoryStream();
            using(ExcelPackage excelPackage = new ExcelPackage(memoryStream))
            {
                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("PersonsSheet");
                worksheet.Cells["A1"].Value = "PersonName";
                worksheet.Cells["B1"].Value = "Email";
                worksheet.Cells["C1"].Value = "DateOfBirth";
                worksheet.Cells["D1"].Value = "Age";
                worksheet.Cells["E1"].Value = "Gender";
                worksheet.Cells["F1"].Value = "Country";
                worksheet.Cells["G1"].Value = "Address";

                using (ExcelRange headerCells = worksheet.Cells["A1:G1"])
                {
                    headerCells.Style.Font.Bold = true;
                    headerCells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerCells.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                int row = 2;
                //List<PersonResponse> persons = _personsRepository.Persons.Include("Country").Select(temp => temp.ToPersonResponse()).ToList();
                List<PersonResponse> persons = await GetAllPersons();
                foreach (PersonResponse person in persons)
                {
                    worksheet.Cells[row, 1].Value = person.PersonName;
                    worksheet.Cells[row, 2].Value = person.Email;
                    worksheet.Cells[row, 3].Value = person.DateOfBirth?.ToString("dd MMMM yyyy");
                    worksheet.Cells[row, 4].Value = person.Age;
                    worksheet.Cells[row, 5].Value = person.Gender;
                    worksheet.Cells[row, 6].Value = person.Country;
                    worksheet.Cells[row, 7].Value = person.Address;
                    row++;
                }
                worksheet.Cells[$"A1:H{row}"].AutoFitColumns();
                await excelPackage.SaveAsync();
            }
            memoryStream.Position = 0;
            return memoryStream;
        }
    }
}
