using Acess_Data_Layer;
using Acess_Data_Layer.Interfaces;
using System.Threading.Tasks;

namespace Acess_Data_Layer.Repositories
{
    public interface IPersonRepository : IGenricRepository<PersonDto>
    {
        Task<PersonDto> GetByNationalNoAsync(string nationalNo);
        Task<bool> IsNationalNoExistAsync(string nationalNo);
    }
}   