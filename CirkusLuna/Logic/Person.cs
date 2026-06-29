namespace CirkusLuna.Logic
{
    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Number { get; set; }
        public Person(string firstName, string lastName, string number)
        {
            FirstName = firstName;
            LastName = lastName;
            Number = number;
        }
        public override string ToString()
        {
            return FirstName + " " + Number;
        }
    }
}
