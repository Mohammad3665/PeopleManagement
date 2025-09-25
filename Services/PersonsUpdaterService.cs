using Entities;
using Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using Services.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class PersonsUpdaterService : IPersonsUpdaterService
    {
        //private field
        private readonly PersonsDbContext _db;
        private readonly ILogger<PersonsUpdaterService> _logger;

        //constructor
        //Dependecy injection
        public PersonsUpdaterService(PersonsDbContext personsDbContext, ILogger<PersonsUpdaterService> logger)
        {
            _db = personsDbContext;
            _logger = logger;
        }
        public async Task<PersonResponse> UpdatePerson(PersonUpdateRequest? personUpdateRequest)
        {
            if (personUpdateRequest == null)
                throw new ArgumentNullException(nameof(Person));

            //validation
            ValidationHelper.ModelValidation(personUpdateRequest);

            //get matching person object to update
            Person? matchingPerson = await _db.Persons.FirstOrDefaultAsync(temp => temp.PersonID == personUpdateRequest.PersonID);
            if (matchingPerson == null)
            {
                throw new InvalidPersonIDExample("Given person id doesn't exist");
            }

            //update all details
            matchingPerson.FirstName = personUpdateRequest.FirstName;
            matchingPerson.LastName = personUpdateRequest.LastName.ToString();
            matchingPerson.Email = personUpdateRequest.Email;
            matchingPerson.DateOfBirth = personUpdateRequest.DateOfBirth;
            matchingPerson.PhoneNumber = personUpdateRequest.PhoneNumber;
            matchingPerson.Job = personUpdateRequest.Job;
            matchingPerson.Avatar = personUpdateRequest.Avatar;
            await _db.SaveChangesAsync();
            return matchingPerson.ToPersonResponse();
        }
    }
}
