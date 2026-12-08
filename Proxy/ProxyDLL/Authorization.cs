using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ProxyDLL
{
    public class Authorization : IAuthorization
    {
        string[] usernames = { "user1", "user2", "user3" };
        string[] passwords = { "1111", "2222", "3333" };
        int index = -1;

        public bool CheckAccess(string password)
        {
            if(index != -1)
            {
                if (passwords[index] == password)
                {
                    index = -1;
                    return true;
                }
            }

            return false;
        }

        public bool RequestAccess(string username)
        {
            if(usernames.Contains(username))
            {
                for(int i = 0; i < usernames.Length; i++)
                {
                    if (usernames[i] == username)
                    {
                        index = i;
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
