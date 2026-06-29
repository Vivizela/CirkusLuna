using System.Security.Cryptography.X509Certificates;

namespace CirkusLuna.Logic
{
    public abstract class Animal
    {
        public Animal()
        {
            Console.WriteLine("Hey, it's me, the animal of a currently non-descript type, but I DO have one, surely.");
        }
        public virtual void Eat()
        {
            Console.WriteLine("Wow, we animals of a definite type sure do love to consume!");
        }
    }
}
