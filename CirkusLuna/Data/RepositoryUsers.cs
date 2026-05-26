using Microsoft.AspNetCore.SignalR;

namespace CirkusLuna.Data
{
    public static class RepositoryUsers
    {
        private static List<Logic.User> users = new List<Logic.User>();

        public static bool AddUser(string name, string email, string password, bool isAdmin)
        {
            foreach (Logic.User user in users)
            {
                if (user.Email == email)
                {
                    return false;
                }
            }
            users.Add(new Logic.User(name, email, password, isAdmin));
            return true;
        }

        public static Logic.User GetUser(string email)
        {
            foreach (Logic.User user in users)
            {
                if (user.Email == email)
                {
                    return user;
                }
            }
            return null;
        }

        public static bool DeleteUser(string email)
        {
            foreach (Logic.User user in users)
            {
                if (user.Email == email)
                {
                    users.Remove(user);
                    return true;
                }
            }
            return false;
        }

        public static List<Logic.User> GetAllUsers()
        {
            return users;
        }




    }
}

