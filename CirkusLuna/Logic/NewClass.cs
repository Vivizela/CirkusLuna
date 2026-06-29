using CirkusLuna.Data;
using System.Security.Cryptography.X509Certificates;

namespace CirkusLuna.Logic
{
    public class NewClass
    {
        private string _smallName;
        public string BigName { get; set; }

        public bool NewMethod()
        {
            if (Program.LoggedInUser == RepositoryUsers.GetUser("john@johnsnon.com"))
            {
                Console.WriteLine("True");
                return (true);
            }
            else
            {
                Console.WriteLine("False");
                return (false);
            }
        }
        public NewClass(string bigName)
        {
            BigName = bigName;
        }
    }
}
