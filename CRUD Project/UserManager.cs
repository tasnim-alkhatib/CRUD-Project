using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CRUD_Project
{
    internal class UserManager
    {
        public List<User> users { get; set; } = new List<User>();

        // Add User
        public void Add_User()
        {
            Console.WriteLine(">>>---------------------- Add User ----------------------<<<");

            string name = GetInput("Enter Name: ");
            string email = GetInput("Enter Email: ");
            string phoneNumber = GetInput("Enter Phone Number: ");

            var newUser = new User { Name = name, Email = email, PhoneNumber = phoneNumber };
            users.Add(newUser);

            Console.WriteLine(">>>--------------- User Added Successfully --------------<<<");
            User_Details(newUser);
        }
        public string GetInput(string message)
        {
            Console.Write(message);
            return Console.ReadLine();
        }

        // Update Date
        public void Update_Data()
        {
            Console.WriteLine(">>>-------------------- Update User ---------------------<<<");
            if (users.Count == 0)
            {
                Console.WriteLine("No Users to Update.");
                return;
            }

            string phoneNumber = GetInput("Enter The Phone Number of The User That You Want to Update: ");
            User userToUpdate = users.Find(x => x.PhoneNumber == phoneNumber);

            if (userToUpdate == null)
            {
                Console.WriteLine("User Not Found.");
                return;
            }

            int wanted = 0;
            do
            {
                Console.WriteLine("1. Name\n2. Email\n3. Phone Number");
                Console.Write("Choose which one do you need to update (1,2,3): ");
                bool isValid = int.TryParse(Console.ReadLine(), out wanted);

                if (!isValid || wanted > 3 || wanted < 1)
                {
                    Console.WriteLine("\nInvalid input, please try again.\n");
                    Console.WriteLine("");
                    wanted = 0;
                }
            } while (wanted <= 0);

            switch (wanted)
            {
                case 1:
                    userToUpdate.Name = GetInput("Enter New Name: ");
                    Console.WriteLine("Name Updated Successfully!");
                    break;
                case 2:
                    userToUpdate.Email = GetInput("Enter New Email: ");
                    Console.WriteLine("Email Updated Successfully!");
                    break;
                case 3:
                    userToUpdate.PhoneNumber = GetInput("Enter New Phone Number: ");
                    Console.WriteLine("Phone Number Updated Successfully!");
                    break;
            }

            User_Details(userToUpdate);
        }
        
        // Delete User
        public void Delete_User()
        {
            Console.WriteLine(">>>-------------------- Delete User ---------------------<<<");
            if (users.Count == 0)
            {
                Console.WriteLine("No Users to Delete.");
                return;
            }

            string phoneNumber = GetInput("Enter The Phone Number of The User That You Want to Delete: ");
            User userToDelete = users.Find(x => x.PhoneNumber == phoneNumber);

            if (userToDelete == null)
            {
                Console.WriteLine("User Not Found.\n");
                return;
            }

            users.Remove(userToDelete);
            Console.WriteLine("User Deleted Successfully!\n");
        }
        
        // Print All Users
        public void PrintAllUsers()
        {
            if (users.Count == 0)
            {
                Console.WriteLine("No Users to Display.\n");
                return;
            }

            for (int i = 0; i < users.Count; i++)
            {
                Console.WriteLine($"--------------------- User {i + 1} ---------------------");
                Console.WriteLine($"Name: {users[i].Name}");
                Console.WriteLine($"Email: {users[i].Email}");
                Console.WriteLine($"Phone Number: {users[i].PhoneNumber}");
            }
        }

        // Print User Details
        public void User_Details(User user)
        {
            Console.WriteLine("\n>>>-------------------- User Details --------------------<<<");
            Console.WriteLine($"Name: {user.Name}");
            Console.WriteLine($"Email: {user.Email}");
            Console.WriteLine($"Phone Number: {user.PhoneNumber}");
            Console.WriteLine();
        }
    }
}
