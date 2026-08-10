namespace Acess_Data_Layer.Interfaces
{
    public interface IPersonQueries : IEntityQueries
    {
        string SelectByNationalNo { get; }
        string IsExistsByNationalNo { get; }
    }
}
