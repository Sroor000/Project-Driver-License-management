using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acess_Data_Layer
{
    public class ConnectionConfiguration
    {
      static  string  connectionString=> "Server =.; DataBase=DVLD;User ID = sa; Password=123456;";
        public static string ConnectionString()
        {
            return connectionString;
        }
        public override string ToString()
        {
            return connectionString;
        }
    }
}
