using System;


namespace CRUD_Project
{
    internal class Program
    {
        static int Choose()
        {
            int select;
            while (true)
            {
                Console.WriteLine("1. Add User." +
                    "\n2. Update Data of User." +
                    "\n3. Delete User." +
                    "\n4. Print All Users.");
                Console.Write("Select the number for the function you need to use: ");
                bool isValid = int.TryParse(Console.ReadLine(), out select);

                Console.WriteLine();

                if (!isValid || select < 1 || select > 4)
                    Console.WriteLine("Invalid number selected, try again.\n");

                else
                    break;
            }
            return select;
        }
        static void Main(string[] args)
        {
            UserManager manager = new UserManager();

            while (true)
            {
                int select = Choose();

                switch (select)
                {
                    case 1:
                        manager.Add_User();
                        break;
                    case 2:
                        manager.Update_Data();
                        break;
                    case 3:
                        manager.Delete_User();
                        break;
                    case 4:
                        manager.PrintAllUsers();
                        break;
                }

                Console.Write("Do you want to perform another action? (y/n): ");
                char answer = Convert.ToChar(Console.ReadLine().ToLower());


                if (answer != 'y')
                {
                    Console.WriteLine("Thank You, Bye!");
                    break;
                }
                Console.WriteLine();

            }

        }
    }
}