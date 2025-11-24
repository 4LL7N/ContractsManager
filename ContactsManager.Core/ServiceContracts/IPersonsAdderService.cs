using ServiceContracts.DTO;
using ServiceContracts.Enums;

namespace ServiceContracts
{
    /// <summary>
    /// Represents buisness logic for manipulating Person Entity
    /// </summary>
    public interface IPersonsAdderService
    {
        /// <summary>
        /// Adds a new Person into the list of Persons 
        /// </summary>
        /// <param name="personAddRequest">Person object to add in PersonAddRequest object format</param>
        /// <returns>Returns the same person details, along with newly generated PersonID</returns>
        Task<PersonResponse> AddPerson(PersonAddRequest? personAddRequest);
    }
}
