using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProxyDLL
{
    public class AuthorizationProxy : IAuthorization
    {
        IAuthorization auth;

        public AuthorizationProxy(IAuthorization authorization)
        {
            auth = authorization;
        }

        public bool CheckAccess(string password)
        {
            return auth.CheckAccess(password);
        }

        public bool RequestAccess(string username)
        {
            return auth.RequestAccess(username);
        }

        public bool Authorize(string username, string password)
        {
            return RequestAccess(username) && CheckAccess(password);
        }
    }
}
