namespace CirkusLuna.Logic
{
    public class DictionaryClass
    {
        public Dictionary<string, Person> people = new Dictionary<string, Person>();
        public void DictionaryAdd(string number, string firstName, string lastName)
        {
            people.Add(number, new Person(firstName, lastName, number));
        }
        public Person FindPerson()
        {
            Person foundPerson = null;
            string searchPerson = Console.ReadLine();
            try
            {
                foundPerson = people[searchPerson];
            }
            catch (Exception ex)
            {
                Console.WriteLine("There is no person with that number.");
                return null;
            }
            Console.WriteLine("Here is the person you looked for: " + foundPerson);
            return foundPerson;
        }
        public List<Person> FilterFirstName()
        {
            List<Person> filteredPeople = new List<Person>();
            string firstNameSearch = Console.ReadLine();
            foreach (var (number, person) in people)
            {
                if (person.FirstName == firstNameSearch)
                {
                    filteredPeople.Add(person);
                }
            }    
            foreach (Person person in filteredPeople)
            {
                Console.WriteLine("Navn: " + person.FirstName + " " + person.LastName);
            }
            return filteredPeople;
        }
    }
}
