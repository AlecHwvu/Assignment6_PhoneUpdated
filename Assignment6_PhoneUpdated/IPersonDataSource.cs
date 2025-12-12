using System.Collections.Generic;

namespace Assignment6_PhoneUpdated
{
    public interface IPersonDataSource
    {
        IEnumerable<Person> GetPeople(); // Get all people
        IEnumerable<Person> GetPeople(string filter);
        void AddPerson(Person person);
        void DeletePerson(Person person); // Delete a person
        void SaveChanges();
    }
}