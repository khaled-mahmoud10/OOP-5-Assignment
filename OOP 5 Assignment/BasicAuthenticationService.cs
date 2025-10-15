using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_5_Assignment
{
    internal class BasicAuthenticationService : IAuthenticationService  
    {
       Users[] users;
        public BasicAuthenticationService()
        { 
            users = new Users[]
            {
                    new Users {UserName = "user number 1" , Password = "pwd" , Rule = "Admin" },
                     new Users {UserName = "user number 2" , Password = "pwd" , Rule = "User" },
                      new Users {UserName = "user number 2" , Password = "pwd" , Rule = "guest" }
            };
        }
        public bool AuthenticateUser(string username, string Password)
        {
            foreach (var user in users)
            {
                if (user.UserName == username && user.Password == Password)
                {
                    return true;
                }

            }
            return false;
        }

        public bool AuthorizeUser(string username, string rule)
        {
            foreach (var user in users)
            {
                if (user.UserName == username && user.Rule == rule)
                {
                    return true;
                }

            }
            return false;
        }
    }
}
