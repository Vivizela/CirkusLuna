using CirkusLuna.Logic;
namespace CirkusLuna.Data
{
    public static class RepositoryUsers
    {
        private static List<User> users = new List<User>();

        /// <summary>
        /// Adds a new user to the repository, as long as the email is not already in use. Returns true if the user was added successfully, false otherwise.
        /// </summary>
        public static bool AddUser(string name, string email, string password, bool isAdmin)
        {
            foreach (User user in users)
            {
                if (user.Email == email)
                {
                    return false;
                }
            }
            users.Add(new User(name, email, password, isAdmin));
            return true;
        }

        public static User GetUser(string email)
        {
            foreach (User user in users)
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
            foreach (User user in users)
            {
                if (user.Email == email)
                {
                    users.Remove(user);
                    return true;
                }
            }
            return false;
        }

        public static List<User> GetAllUsers()
        {
            return users;
        }




    }
}

