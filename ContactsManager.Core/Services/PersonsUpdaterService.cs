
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
    public class PersonsUpdaterService : IPersonsUpdaterService
    {
        //private readonly List<Person> _persons;
        //private readonly ApplicationDbContext _db;
        private readonly IPersonsRepository _personsRepository;
        //private readonly ICountriesService _countriesService;

        private readonly ILogger<PersonsGetterService> _logger;

        private readonly IDiagnosticContext _diagnosticContext;
        //public PersonsService(ApplicationDbContext personsDbContext, ICountriesService countriesService)
        public PersonsUpdaterService(IPersonsRepository personsRepositroy, ILogger<PersonsGetterService> logger, IDiagnosticContext diagnosticContext)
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

        public async Task<PersonResponse> UpdatePerson(PersonUpdateRequest? personUpdateRequest)
        {
            if(personUpdateRequest == null)
            {
                throw new ArgumentNullException(nameof(personUpdateRequest));
            }

            //validation
            ValidationHepler.ModelValidation(personUpdateRequest);

            //get matching person object to update
            //Person? matchingPerson = await _personsRepository.Persons.FirstOrDefaultAsync((temp)=>temp.PersonID == personUpdateRequest.PersonID);
            Person? matchingPerson = await _personsRepository.GetPersonByPersonID(personUpdateRequest.PersonID);
            if (matchingPerson == null)
            {
                //made custom exception
                //throw new ArgumentException("Given person id does not exits");
                throw new InvalidPersonIDException("Given person id does not exits");
            }
            
            //update details
            matchingPerson.PersonName = personUpdateRequest.PersonName;
            matchingPerson.Email = personUpdateRequest.Email;
            matchingPerson.DateOfBirth = personUpdateRequest.DateOfBirth;
            matchingPerson.Gender = personUpdateRequest.Gender.ToString(); ;
            matchingPerson.CountryID = personUpdateRequest.CountryID;
            matchingPerson.Address = personUpdateRequest.Address;
            matchingPerson.ReciveNewsLetters = personUpdateRequest.ReciveNewsLetters;
            //await _personsRepository.SaveChangesAsync();//UPDATED
            await _personsRepository.UpdatePerson(matchingPerson);//ADDED
            return matchingPerson.ToPersonResponse();
        }

    }
}
