using Acess_Data_Layer.Interfaces;


namespace Acess_Data_Layer.Queries
{
    public class PersonQueries : IPersonQueries
    {
        // 1. تنفيذ الاستعلامات العامة من IEntityQueries
        public string SelectById { get; } = @"
            SELECT * FROM People 
            WHERE PersonID = @PersonID AND IsDeleted = 0;";

        public string SelectAll { get; } = @"
            SELECT * FROM People 
            WHERE IsDeleted = 0;";

        public string Insert { get; } = @"
            INSERT INTO People 
            (NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gender, Address, Phone, Email, NationalityCountryID, ImagePath, IsDeleted, CreatedAt)
            VALUES 
            (@NationalNo, @FirstName, @SecondName, @ThirdName, @LastName, @DateOfBirth, @Gender, @Address, @Phone, @Email, @NationalityCountryID, @ImagePath, 0, GETUTCDATE());
            SELECT SCOPE_IDENTITY();";

        public string Update { get; } = @"
            UPDATE People 
            SET NationalNo = @NationalNo,
                FirstName = @FirstName,
                SecondName = @SecondName,
                ThirdName = @ThirdName,
                LastName = @LastName,
                DateOfBirth = @DateOfBirth,
                Gender = @Gender,
                Address = @Address,
                Phone = @Phone,
                Email = @Email,
                NationalityCountryID = @NationalityCountryID,
                ImagePath = @ImagePath,
                LastUpdatedAt = GETUTCDATE(),
                LastUpdatedByUserID = @LastUpdatedByUserID
            WHERE PersonID = @PersonID AND IsDeleted = 0;";

        public string SoftDelete { get; } = @"
            UPDATE People 
            SET IsDeleted = 1, 
                LastUpdatedAt = GETUTCDATE() 
            WHERE PersonID = @PersonID;";

        // 2. تنفيذ الاستعلامات الخاصة بـ Person من IPersonQueries
        public string SelectByNationalNo { get; } = @"
            SELECT * FROM People 
            WHERE NationalNo = @NationalNo AND IsDeleted = 0;";

        public string IsExistsByNationalNo { get; } = @"
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM People WHERE NationalNo = @NationalNo AND IsDeleted = 0
            ) THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END;";
    }
}