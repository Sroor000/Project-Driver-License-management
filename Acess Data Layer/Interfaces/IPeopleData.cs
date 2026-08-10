namespace Acess_Data_Layer.Interfaces
{
    public interface IPeopleData : IAccessData
    {
        PeopleDTO Find(int ID);
        PeopleDTO Find(string National_no);

        bool Update(PeopleDTO DtoPeople);
        int Insert(PeopleDTO DtoPeople);

    }
   
}
