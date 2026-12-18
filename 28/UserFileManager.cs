using System;
using System.Collections.Generic;
using System.IO;

namespace WpfApp3
{
    public class UserFileManager
    {
        private readonly string filePath = "users.txt";

        public void SaveUsers(List<User> users)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                foreach (User user in users)
                {
                    if (user is Client client)
                    {
                        writer.WriteLine($"{client.Login}|{client.Password}|{client.FullName}|Client|{client.CardNumber}");
                    }
                    else if (user is Employee emp)
                    {
                        writer.WriteLine($"{emp.Login}|{emp.Password}|{emp.FullName}|Employee|{emp.Department?.Name}");
                    }
                }
            }
        }

        public List<User> LoadUsers()
        {
            List<User> loadedUsers = new List<User>();
            if (!File.Exists(filePath))
            {
                return loadedUsers;
            }

            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 5)
                    {
                        string login = parts[0];
                        string password = parts[1];
                        string fullName = parts[2];
                        string role = parts[3];
                        string extra = parts[4];

                        if (role == "Client")
                        {
                            loadedUsers.Add(new Client
                            {
                                Login = login,
                                Password = password,
                                FullName = fullName,
                                CardNumber = extra
                            });
                        }
                        else if (role == "Employee")
                        {
                            loadedUsers.Add(new Employee
                            {
                                Login = login,
                                Password = password,
                                FullName = fullName,
                                Department = new Department { Name = extra }
                            });
                        }
                    }
                }
            }
            return loadedUsers;
        }
    }
}
