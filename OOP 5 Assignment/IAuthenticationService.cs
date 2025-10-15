using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_5_Assignment
{
    internal interface IAuthenticationService
    {
        bool AuthenticateUser(string username, string Password);
        bool AuthorizeUser(string username, string rule);
    }
}
