using Common;
using Common.Enums;
using System.Linq;
using System.Runtime.Intrinsics.X86;

namespace Session1_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            /*
           var res =  Enum.GetValues(typeof(WeekDays));
            foreach (var item in res)
            {
                Console.WriteLine(item);
            }
            */
            #endregion

            #region q2
            /*
            Console.WriteLine("Enter season name:");
            Season selected;
            while (!Enum.TryParse(Console.ReadLine(), out selected))
                Console.WriteLine("Invalid season name, try again:");

            Console.WriteLine($"You selected: {selected}");

            switch(selected)
            {
                case Season.Spring:
                    Console.WriteLine("(March - May)");
                    break;
                case Season.Summer:
                    Console.WriteLine("(June - August)");
                    break;
                case Season.Winter:
                    Console.WriteLine("(December - February)");
                    break;
                case Season.Autumn:
                    Console.WriteLine("(September - November)");
                    break;
            }
            */
            #endregion

            #region q3
            /*
            Permissions userPermission = new Permissions();
            userPermission = Permissions.Read;
            userPermission |= Permissions.Write;
            userPermission ^= Permissions.Delete;
            userPermission &= Permissions.Read;
            */
            #endregion

            #region q4
            /*
            Console.WriteLine("enter your color");
            Colors selected;
            if (!Enum.TryParse(Console.ReadLine(),true, out selected))
            {
                Console.WriteLine("not primary color");

            }
            else
            {
                Console.WriteLine("primary color");
            }
            */
            #endregion

            #region q5
            /*
            var read = new Permission { Id = 1, Name = "Read" };
            var write = new Permission { Id = 2, Name = "Write" };
            var delete = new Permission { Id = 3, Name = "Delete" };

            var Admin  = new Role { Name = "admin" };
            Admin.Permissions.Add(read);
            Admin.Permissions.Add(write);
            Admin.Permissions.Add(delete);

            var Editor = new Role { Name = "editor" };
            Editor.Permissions.Add(read);
            Editor.Permissions.Add(write);

            var Viewer = new Role { Name = "viewer" };
            Viewer.Permissions.Add(read);

            var User = new User { Name = "saad" };
            User.Roles.Add(Admin);
            User.Roles.Add(Editor);

            Console.WriteLine($"user name {User.Name}");
            foreach (var role in User.Roles)
            {
                Console.WriteLine($"Role Name {role.Name}");

                foreach (var permission in role.Permissions)
                {
                    Console.WriteLine(permission.Name);
                }
            }
            */
            #endregion

            #region q6
            /*
            Permissions permissions = new Permissions();
            permissions = Permissions.Read;
            permissions |= Permissions.Execute;
            permissions |= Permissions.Write;
            permissions &= ~Permissions.Write;
            permissions ^= Permissions.Execute;
            permissions ^= Permissions.Execute;
            if (permissions.HasFlag(Permissions.Write))
            {
                Console.WriteLine("Write in permissions");
            }
            else
            {
                Console.WriteLine("Write is not permissions");
            }
            
            if (permissions.HasFlag(Permissions.Execute) && permissions.HasFlag(Permissions.Read))
            {
                Console.WriteLine("User is ALLOWED to run this program");
            }
            else
            {
                Console.WriteLine("User is DENIED to run this program");
            }

            if (permissions.HasFlag(Permissions.Delete))
            {
                Console.WriteLine("User can DELETE records");
            }
            else
            {
                Console.WriteLine("User cannot DELETE records");
            }

            if (permissions == 0)
                Console.WriteLine("User has NO ACCESS")
            */
            #endregion

            #region q7
            /*
            static bool CanPerformAction(Permissions userPermissions, Permissions[] requiredPermissions)
            {
                if (requiredPermissions == null)
                {
                    Console.WriteLine("Invalid request: no permissions specified.");
                    return false;
                }
                else if (userPermissions == 0)
                {
                    Console.WriteLine("Access Denied: User has no permissions.");
                    return false;
                }

                foreach (var permission in requiredPermissions)
                {
                    if(!userPermissions.HasFlag(permission))
                    {
                        Console.WriteLine($"missing Permission {permission}");
                        return false;
                    }
                }
                if (requiredPermissions.Contains(Permissions.Delete) && !userPermissions.HasFlag(Permissions.Execute))
                {
                    Console.WriteLine("Delete requires Execute permission");
                    return false;
                }

                if (requiredPermissions.Contains(Permissions.Write) && !userPermissions.HasFlag(Permissions.Read))
                {
                    Console.WriteLine("Write requires Read permission");
                    return false;
                }

                Console.WriteLine("Action ALLOWED for all required permissions.");
                return true;


            }
            */
            #endregion

            #region q8
            /*
            static int CalculateAverage(int[] numbers)
            {
                if (numbers == null)
                {
                    Console.WriteLine("Error: input array is null");
                    return -1;
                }
                if (numbers.Length == 0)
                {
                    Console.WriteLine("Error: no numbers provided");
                    return -1;
                }

                List<int> validNumbers = new List<int>();
                foreach (int number in numbers.Distinct())
                {
                    if (number < 0)
                    {
                        Console.WriteLine("Warning: negative number detected, skipping it");
                        continue;
                    }
                    if (number > 1000)
                    {
                        Console.WriteLine($"Value too large, skipped: {number}");
                        continue;
                    }
                    validNumbers.Add(number);
                    
                    
                }
                if (validNumbers.Count == 0)
                {
                    Console.WriteLine("Error: no valid numbers to calculate average");
                    return -1;
                }

                int sum = validNumbers.Sum();
                int count = validNumbers.Count();
                int avg = sum / count;

                Console.WriteLine($"Sum: {sum}");
                Console.WriteLine($"Count: {count}");
                Console.WriteLine($"Average: {avg}");

                if (avg == 0)
                {
                    Console.WriteLine("Average is zero, check input data.");
                }
                if (avg > 500)
                {
                    Console.WriteLine($"High average detected: {avg}");

                }
                return avg;
            }

            */
            #endregion

        }
    }

     
}
