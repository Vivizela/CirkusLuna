namespace CirkusLuna.Logic
{
    public class Giraffe : Animal
    {
        public override void Eat()
        {
            base.Eat();
            Console.WriteLine("As I am a giraffe, I like to eat leaves.");
        }
    }
}
