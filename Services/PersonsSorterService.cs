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
    public class PersonsSorterService : IPersonsSorterService
    {
        //private field
        private readonly PersonsDbContext _db;
        private readonly ILogger<PersonsSorterService> _logger;

        //constructor
        //Dependecy injection
        public PersonsSorterService(PersonsDbContext personsDbContext, ILogger<PersonsSorterService> logger)
        {
            _db = personsDbContext;
            _logger = logger;
        }

        public async Task<List<PersonResponse>> GetSortedPersons(List<PersonResponse> allPersons, string sortBy, SortOrderOptions sortOrder)
        {
            _logger.LogInformation("GetSortedPersons of PersonService");
            if (string.IsNullOrEmpty(sortBy))
                return allPersons;

            List<PersonResponse> sortedPersons = (sortBy, sortOrder) switch
            {
                (nameof(PersonResponse.FirstName), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.FirstName, StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(PersonResponse.FirstName), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.FirstName, StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(PersonResponse.LastName), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.LastName, StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(PersonResponse.LastName), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.LastName, StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(PersonResponse.Email), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.Email, StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(PersonResponse.Email), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.Email, StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(PersonResponse.DateOfBirth), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.DateOfBirth).ToList(),

                (nameof(PersonResponse.DateOfBirth), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.DateOfBirth).ToList(),

                (nameof(PersonResponse.Age), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.Age).ToList(),

                (nameof(PersonResponse.Age), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.Age).ToList(),



                _ => allPersons
            };

            return sortedPersons;
        }
    }
}
