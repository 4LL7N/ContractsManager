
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
    public class PersonsDeleterService : IPersonsDeleterService
    {
        //private readonly List<Person> _persons;
        //private readonly ApplicationDbContext _db;
        private readonly IPersonsRepository _personsRepository;
        //private readonly ICountriesService _countriesService;

        private readonly ILogger<PersonsGetterService> _logger;

        private readonly IDiagnosticContext _diagnosticContext;
        //public PersonsService(ApplicationDbContext personsDbContext, ICountriesService countriesService)
        public PersonsDeleterService(IPersonsRepository personsRepositroy, ILogger<PersonsGetterService> logger, IDiagnosticContext diagnosticContext)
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

       

        public async Task<bool> DeletePerson(Guid? personID)
        {
            if(personID == null)
            {
                throw new ArgumentNullException(nameof(personID));
            }

            //Person? person = await _personsRepository.Persons.FirstOrDefaultAsync(temp => temp.PersonID == personID);
            Person? person = await _personsRepository.GetPersonByPersonID(personID.Value);
            if (person == null)
            {
                return false;
            }
            //_db.Persons.RemoveAll(person => person.PersonID == personID);

            //bull shit this is not same
            //_db.Persons.Remove(
            //   _db.Persons.First(person => person.PersonID == personID)
            //);

            //List<Person> peopleToDelete = await _personsRepository.Persons.Where(p => p.PersonID == personID).ToListAsync();

            //foreach (Person personToRemove in peopleToDelete)
            //{
            //    _personsRepository.Persons.Remove(personToRemove);
            //}

            //await _personsRepository.SaveChangesAsync();

            await _personsRepository.DeletePersonByPersonID(personID.Value);
            return true;
        }

    }
}
