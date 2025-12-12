using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6_PhoneUpdated
{
    public class PersonListDataSource : IPersonDataSource
    {
        private readonly List<Person> people = new();

        public PersonListDataSource()
        {
            people.Add(new Person { Id = 1, Name = "Alec Howard", Phone = "218-111-1111" }); // Sample data
            people.Add(new Person { Id = 2, Name = "Bob Dylan", Phone = "304-222-2222" });
            people.Add(new Person { Id = 3, Name = "Charlie Denis", Phone = "333-333-3333" });
        }

        public IEnumerable<Person> GetPeople()
        {
            return people.ToList();
        }

        public IEnumerable<Person> GetPeople(string filter) // Filtered search
        {
            if (string.IsNullOrWhiteSpace(filter))
                return GetPeople();

            return people
                .Where(p => p.Name.ToLower().Contains(filter.ToLower()))
                .ToList();
        }

        public void AddPerson(Person person)
        {
            people.Add(person);
        }

        public void DeletePerson(Person person)
        {
            people.Remove(person);
        }

        public void SaveChanges()
        {
            // No-op for list data source
        }
    }
}



