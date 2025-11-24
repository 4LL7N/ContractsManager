

using Entities;
using ServiceContracts.Enums;
using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.DTO
{
    /// <summary>
    /// Represents the DTO class that contains person details to update
    /// </summary>
    public class PersonUpdateRequest
    {
        [Required(ErrorMessage ="PersonID can not be blank")]
        public Guid PersonID { get; set; }
        [Required(ErrorMessage = "Person Name can not be blank")]
        public string? PersonName { get; set; }
        [Required(ErrorMessage = "Person Name can not be blank")]
        [EmailAddress(ErrorMessage = "Email value should be a valid")]
        public string? Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public GenderOptions? Gender { get; set; }
        public Guid? CountryID { get; set; }
        public string? Address { get; set; }
        public bool? ReciveNewsLetters { get; set; }
        

        /// <summary>
        /// Convert the current object of PersonAddRequest into a new object of Person type
        /// </summary>
        /// <returns>new Person object</returns>
        public Person ToPerson()
        {
            return new Person()
            {
                PersonName = PersonName,
                Email = Email,
                DateOfBirth = DateOfBirth,
                Gender = Gender.ToString(),
                CountryID = CountryID,
                Address = Address,
                ReciveNewsLetters = ReciveNewsLetters
            };
        }
    }
}

