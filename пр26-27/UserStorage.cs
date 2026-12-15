using System.Collections.Generic;
using System.Linq;

namespace WpfApp3
{
    public static class UserStorage
    {
        private static UserFileManager fileManager = new UserFileManager();
        public static List<User> Users { get; private set; }

        static UserStorage()
        {
            LoadFromFile();
        }

        public static void LoadFromFile()
        {
            List<User> usersFromFile = fileManager.LoadUsers();
            if (usersFromFile.Count > 0)
            {
                Users = usersFromFile;
            }
            else
            {
                var dept = new Department { Name = "Отдел выдачи литературы" };
                Users = new List<User>
                {
                    new Client
                    {
                        Login = "client",
                        Password = "123",
                        FullName = "Иванов Иван",
                        CardNumber = "ЧБ-001"
                    },
                    new Employee
                    {
                        Login = "emp",
                        Password = "123",
                        FullName = "Петрова Анна",
                        Department = dept
                    }
                };
                SaveToFile();
            }
        }

        public static void SaveToFile()
        {
            fileManager.SaveUsers(Users);
        }

        public static bool RegisterUser(User newUser)
        {
            if (Users.Any(u => u.Login == newUser.Login))
                return false;

            Users.Add(newUser);
            SaveToFile();
            return true;
        }

        public static void ChangePassword(User user, string newPassword)
        {
            user.Password = newPassword;
            SaveToFile();
        }
    }
}
