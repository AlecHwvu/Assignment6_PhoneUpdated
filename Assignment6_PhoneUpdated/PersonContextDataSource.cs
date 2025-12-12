using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Assignment6_PhoneUpdated
{
    public class PersonContextDataSource : IPersonDataSource // Entity Framework Core data source
    {
        private readonly PersonContext context;

        public PersonContextDataSource()
        {
            context = new PersonContext();
            context.Database.EnsureCreated();
            context.People.Load();
        }

        public IEnumerable<Person> GetPeople()
        { // Get all people
            return context.People.Local.ToBindingList();
        }

        public IEnumerable<Person> GetPeople(string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
                return GetPeople();

            return context.People.Local
                .Where(p => p.Name.ToLower().Contains(filter.ToLower())) // Filter (Ai helped write the LINQ query)
                .ToList();
        }

        public void AddPerson(Person person) // Add a new person
        {
            context.People.Add(person);
        }

        public void DeletePerson(Person person)
        {
            context.People.Remove(person);
        }

        public void SaveChanges()
        {
            context.SaveChanges();
        }
    }
}