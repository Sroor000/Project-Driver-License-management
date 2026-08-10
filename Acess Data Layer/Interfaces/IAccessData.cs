using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acess_Data_Layer.Interfaces
{
    public interface IAccessData
    {
      
       
        
        bool Delete(int ID);
        DataTable GetAllData();
      

    }
   
}
