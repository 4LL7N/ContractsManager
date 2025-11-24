using ServiceContracts.DTO;
using ServiceContracts.Enums;

namespace ServiceContracts
{
    /// <summary>
    /// Represents buisness logic for manipulating Person Entity
    /// </summary>
    public interface IPersonsUpdaterService
    {
        

        /// <summary>
        /// Updates teh specified person details based on the given personID
        /// </summary>
        /// <param name="personUpdateRequest">Person details to update, including person id</param>
        /// <returns>Returns the person response object after updating</returns>
        Task<PersonResponse> UpdatePerson(PersonUpdateRequest? personUpdateRequest);

       
    }
}
