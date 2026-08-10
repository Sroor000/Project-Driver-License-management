using Project_Driver_License_management;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Acess_Data_Layer.UserData
{
    public class ClsDataUserAccess
    {
        private static void AddParameterToUserCommand(SqlCommand cmd,UserDTO userDTO)
        {
            cmd.Parameters.AddWithValue("@UserID", userDTO.UserID);
            cmd.Parameters.AddWithValue("@UserName", userDTO.UserName);
            cmd.Parameters.AddWithValue("@PersonID", userDTO.PersonID);
            cmd.Parameters.AddWithValue("@Active", userDTO.Active);
            cmd.Parameters.AddWithValue("@Password", userDTO.Password);

        }
        private static UserDTO MapReaderToUserDTO(SqlDataReader reader)
        {
            return new UserDTO
            {
                UserID = (int)reader["UserID"],
                UserName = reader["UserName"].ToString(),
                Active = reader["IsActive"].ToString() == "True",
                PersonID = (int)reader["PersonID"],
                
                Password = reader["Password"].ToString()
            };
        }
        public static DataTable ISExist_User(string UserID, string Password)
        {
            return ClsDataBase.GenralQuery("select top 1 * from Users where UserID=@UserID");

        }
        public static bool ISExist_User(int UserID)
        {
            bool isExist = false;

            string query = "select top 1 * from Users where UserID=@UserID";
            using (SqlConnection con = DatabaseConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    cmd.Parameters.AddWithValue("@UserID", UserID);
                    isExist = cmd.ExecuteReader().HasRows;

                }
                catch (Exception e) {  }
                finally { con.Close(); }
            }
            return isExist;

        }
        public static bool Get_UserData_UserandPassword(
    ref int UserID,
   ref string UserName,
    ref string Password,
    ref int PersonID,
    ref string FullName, ref bool Active)
        {
            bool isFound = false;
            string query = "SELECT   Users.*,fullname = People.FirstName + ' ' + People.SecondName + ' ' +   People.ThirdName + ' ' + People.LastName " +
                  "FROM   Users INNER JOIN  " +
                  " People ON Users.PersonID = People.PersonID WHERE    Users.UserName = @UserName And Users.Password=@Password";


            using (SqlConnection con = DatabaseConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {

                cmd.Parameters.AddWithValue("@UserName", UserName);
                cmd.Parameters.AddWithValue("@Password", Password);

                try
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            UserID = Convert.ToInt32(reader["UserID"]);
                            PersonID = Convert.ToInt32(reader["PersonID"]);
                            FullName = reader["FullName"].ToString();
                            Active = reader["isActive"].ToString() == "True" ? true : false;
                        }
                    }
                }
                catch (Exception e)
                {
                   
                }
                finally { con.Close(); }
            }
            return isFound;
        }
        public static bool Get_UserData_ByID(
  ref int UserID,
    ref string UserName,
    ref string Password,
    ref int PersonID,
    ref string FullName, ref bool Active)
        {
            bool isFound = false;
            string query = "SELECT   Users.*,fullname = People.FirstName + ' ' + People.SecondName + ' ' +   People.ThirdName + ' ' + People.LastName " +
                "FROM   Users INNER JOIN  " +
                " People ON Users.PersonID = People.PersonID WHERE    Users.UserID = @UserID";


            using (SqlConnection con = DatabaseConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {

                cmd.Parameters.AddWithValue("@UserID", UserID);

                try
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            UserName = reader["UserName"].ToString();
                            Password = reader["Password"].ToString();
                            PersonID = Convert.ToInt32(reader["PersonID"]);
                            FullName = reader["FullName"].ToString();
                            Active = reader["IsActive"].ToString() == "True" ? true : false;

                        }
                    }
                }
                catch (Exception e)
                {
                    
                }
                finally { con.Close(); }

            }
            return isFound;
        }
        public static bool IsPerson_Link_WithUser(int PersonID)
        {
            string query = "select  top 1 PersonID from Users where PersonID=@PersonID ";

            using (SqlConnection con = DatabaseConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@PersonID", PersonID);
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        return true;
                    }
                }
                catch (Exception e) {  }
                finally { con.Close(); }
            }
            return false;
        }
        public static bool Insert_UserData(int PersonID, string UserName, string Password, bool isActive)
        {
            bool isSuccess = false;


            string query = @"
        INSERT INTO Users 
        (PersonID, UserName, Password, isActive)
        VALUES 
        (@PersonID, @UserName, @Password, @isActive)";

            using (SqlConnection con = DatabaseConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {


                cmd.Parameters.AddWithValue("@PersonID", PersonID);
                cmd.Parameters.AddWithValue("@UserName", UserName);
                cmd.Parameters.AddWithValue("@Password", Password);
                cmd.Parameters.AddWithValue("@isActive", isActive);

                try
                {
                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    isSuccess = rowsAffected > 0;
                }
                catch (Exception e)
                {
                  
                }
                finally
                {

                    con.Close();

                }

            }
            return isSuccess;
        }
        public static int GetUserIDBy_PersonID(int PersonID)
        {
            int UserID = -1;

            string query = @"
        select UserID from Users 
       
    
        Where PersonID=@PersonID";

            using (SqlConnection con = DatabaseConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {


                cmd.Parameters.AddWithValue("@PersonID", PersonID);


                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        UserID = int.Parse(reader["UserID"].ToString());
                    }

                }
                catch (Exception e)
                {
                   
                }
                finally
                {

                    con.Close();

                }
            }
            return UserID;
        }
        public static bool Update_UserData(int UserID, int PersonID, string UserName, string Password, bool isActive)
        {
            bool isSuccess = false;


            string query = @"
        UPDATE Users 
        SET 
            PersonID = @PersonID,
            UserName = @UserName,
            Password = @Password,
            isActive = @isActive
        WHERE 
            UserID = @UserID";

            using (SqlConnection con = DatabaseConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {

                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@PersonID", PersonID);
                cmd.Parameters.AddWithValue("@UserName", UserName);
                cmd.Parameters.AddWithValue("@Password", Password);
                cmd.Parameters.AddWithValue("@isActive", isActive);

                try
                {
                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    isSuccess = rowsAffected > 0;


                }
                catch (Exception e)
                {
                   
                }
                finally
                {
                    con.Close();
                }

            }
            return isSuccess;
        }
        public static DataTable Get_AllUserData()
        {
            return ClsDataBase.GenralQuery(@"SELECT   Users.*,fullname = People.FirstName + ' ' + People.SecondName + ' ' +   People.ThirdName + ' ' + People.LastName 
                FROM   Users INNER JOIN   
                 People ON Users.PersonID = People.PersonID ");
        }
        public static bool DeleteUserData(int UserID)
        {
            bool isSuccess = false;
            if (ISExist_User(UserID))
            {
                string query = "delete from People where UserID=@UserID";
                using (SqlConnection con = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, con)) {
                    try
                    {
                        con.Open();
                        cmd.Parameters.AddWithValue("@UserID", UserID);
                        isSuccess = cmd.ExecuteNonQuery() > 0;

                    }
                    catch (Exception e) { MessageBox.Show(e.Message); }
                    finally { con.Close(); }

                }
            }
          

            return isSuccess;
        }
    }
}
