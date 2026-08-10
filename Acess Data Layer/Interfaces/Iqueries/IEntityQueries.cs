using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acess_Data_Layer.Interfaces
{
    public  interface IEntityQueries
    {
    
        
            string SelectById { get; }
            string SelectAll { get; }
            string Insert { get; }
            string Update { get; }
            string SoftDelete { get; }
        
    }
}
