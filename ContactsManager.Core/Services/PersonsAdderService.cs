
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
    public class PersonsAdderService : IPersonsAdderService
    {
        //private readonly List<Person> _persons;
        //private readonly ApplicationDbContext _db;
        private readonly IPersonsRepository _personsRepository;
        //private readonly ICountriesService _countriesService;

        private readonly ILogger<PersonsGetterService> _logger;

        private readonly IDiagnosticContext _diagnosticContext;
        //public PersonsService(ApplicationDbContext personsDbContext, ICountriesService countriesService)
        public PersonsAdderService(IPersonsRepository personsRepositroy, ILogger<PersonsGetterService> logger, IDiagnosticContext diagnosticContext)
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

        public async Task<PersonResponse> AddPerson(PersonAddRequest? personAddRequest)
        {
            if(personAddRequest == null)
            {
                throw new ArgumentNullException(nameof(personAddRequest));
            }

            //Added validations on model
            //if (string.IsNullOrEmpty(personAddRequest.PersonName)) {
            //    throw new ArgumentException("PersonName can not be empty");
            //}

            //Model validations
            //ValidationContext validationContext = new ValidationContext(personAddRequest);
            //List<ValidationResult> validationResults = new List<ValidationResult>();

            //bool isValid = Validator.TryValidateObject(personAddRequest, validationContext, validationResults, true);

            //if (!isValid)
            //{
            //    throw new ArgumentException(validationResults.FirstOrDefault()?.ErrorMessage);
            //}
            //TOOK THIS CODE INT SERVIES (ValidationHelper); use below

            ValidationHepler.ModelValidation(personAddRequest);

            //convert person AddRequst into Person type
            Person person = personAddRequest.ToPerson();

            //Generate guid PersonID
            person.PersonID = Guid.NewGuid();

            //add it to the person to the list
            //_db.Persons.Add(person);
            //await _personsRepository.SaveChangesAsync();

            await _personsRepository.AddPerson(person);

            //using stored procedure
            //_db.sp_InsertPerson(person);

            //take this in top of this class as seperated method
            //PersonResponse personResponse = person.ToPersonResponse();
            //personResponse.Country = _countriesService.GetCountryByCountryID(personResponse.CountryID)?.CountryName;

            //return ConvertPersonToPersonResponse(person);
            return person.ToPersonResponse();
           
        }

    }
}
