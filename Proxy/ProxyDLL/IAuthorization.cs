using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProxyDLL
{
    public interface IAuthorization
    {
        bool RequestAccess(string username);
        bool CheckAccess(string password);
    }
}
