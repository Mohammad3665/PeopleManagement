using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceContracts;
using ServiceContracts.DTO;
using Services.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class PersonsAdderService : IPersonsAdderService
    {
        private readonly PersonsDbContext _db;
        private readonly ILogger<PersonsAdderService> _logger;
        //constructor
        //Dependecy injection
        public PersonsAdderService(PersonsDbContext personsDbContext, ILogger<PersonsAdderService> logger)
        {
            _db = personsDbContext;
            _logger = logger;
        }

        public async Task<PersonResponse> AddPerson(PersonAddRequest? personAddRequest)
        {
            if (personAddRequest is null)
            {
                throw new ArgumentNullException(nameof(personAddRequest));
            }
            //Model validation
            ValidationHelper.ModelValidation(personAddRequest);

            //Convert PersonAddRequest into Person Type
            Person person = personAddRequest.ToPerson();

            //generate PersonID
            person.PersonID = Guid.NewGuid();

            //add person object to person list
            _db.Persons.Add(person);
            await _db.SaveChangesAsync();

            //Convert the person object to PersonResponse type
            return new PersonResponse();

        }
    }
}
