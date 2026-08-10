using Acess_Data_Layer;
using Acess_Data_Layer.Interfaces;

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace Acess_Data_Layer.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        private readonly string _connectionString;
        private readonly IPersonQueries _queries;

        public PersonRepository(string connectionString, IPersonQueries queries)
        {
            _connectionString = connectionString;
            _queries = queries;
        }

        #region Mapping Helpers
        private static PersonDto MapToPersonDto(SqlDataReader reader)
        {
            return new PersonDto
            {
                Id = Convert.ToInt32(reader[PersonColumns.Id]),
            
                CreatedAt = Convert.ToDateTime(reader[PersonColumns.CreatedAt]),
                

               
                FirstName = reader[PersonColumns.FirstName].ToString(),
                SecondName = reader[PersonColumns.SecondName].ToString(),
                ThirdName = reader[PersonColumns.ThirdName] == DBNull.Value ? null : reader[PersonColumns.ThirdName].ToString(),
                LastName = reader[PersonColumns.LastName].ToString(),
                DateOfBirth = Convert.ToDateTime(reader[PersonColumns.DateOfBirth]),
                Gender = Convert.ToByte(reader[PersonColumns.Gender]),
                Address = reader[PersonColumns.Address].ToString(),
                Phone = reader[PersonColumns.Phone].ToString(),
                Email = reader[PersonColumns.Email] == DBNull.Value ? null : reader[PersonColumns.Email].ToString(),
                NationalityCountryID = Convert.ToInt32(reader[PersonColumns.NationalityCountryID]),
                ImagePath = reader[PersonColumns.ImagePath] == DBNull.Value ? null : reader[PersonColumns.ImagePath].ToString()
            };
        }

        private static void AddPersonParameters(SqlCommand command, PersonDto dto)
        {
        
            command.Parameters.AddWithValue("@FirstName", dto.FirstName);
            command.Parameters.AddWithValue("@SecondName", dto.SecondName);
            command.Parameters.AddWithValue("@ThirdName", (object)dto.ThirdName ?? DBNull.Value);
            command.Parameters.AddWithValue("@LastName", dto.LastName);
            command.Parameters.AddWithValue("@DateOfBirth", dto.DateOfBirth);
            command.Parameters.AddWithValue("@Gender", dto.Gender);
            command.Parameters.AddWithValue("@Address", dto.Address);
            command.Parameters.AddWithValue("@Phone", dto.Phone);
            command.Parameters.AddWithValue("@Email", (object)dto.Email ?? DBNull.Value);
            command.Parameters.AddWithValue("@NationalityCountryID", dto.NationalityCountryID);
            command.Parameters.AddWithValue("@ImagePath", (object)dto.ImagePath ?? DBNull.Value);
           
        }
        #endregion

        #region Read Operations
        public async Task<PersonDto> GetByIdAsync(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(_queries.SelectById, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", id);

                    await connection.OpenAsync();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return MapToPersonDto(reader);
                        }
                    }
                }
            }
            return null;
        }

        public async Task<PersonDto> GetByNationalNoAsync(string nationalNo)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(_queries.SelectByNationalNo, connection))
                {
                    command.Parameters.AddWithValue("@NationalNo", nationalNo);

                    await connection.OpenAsync();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return MapToPersonDto(reader);
                        }
                    }
                }
            }
            return null;
        }

        public async Task<IReadOnlyList<PersonDto>> GetAllAsync()
        {
            List<PersonDto> list = new List<PersonDto>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(_queries.SelectAll, connection))
                {
                    await connection.OpenAsync();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            list.Add(MapToPersonDto(reader));
                        }
                    }
                }
            }
            return list;
        }

        public async Task<bool> IsNationalNoExistAsync(string nationalNo)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(_queries.IsExistsByNationalNo, connection))
                {
                    command.Parameters.AddWithValue("@NationalNo", nationalNo);

                    await connection.OpenAsync();
                    object result = await command.ExecuteScalarAsync();

                    return result != null && Convert.ToBoolean(result);
                }
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            PersonDto dto = await GetByIdAsync(id);
            return dto != null;
        }
        #endregion

        #region Write Operations
        public async Task<PersonDto> AddAsync(PersonDto dto)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(_queries.Insert, connection))
                {
                    AddPersonParameters(command, dto);

                    await connection.OpenAsync();
                    object insertedId = await command.ExecuteScalarAsync();

                    if (insertedId != null && int.TryParse(insertedId.ToString(), out int newId))
                    {
                        dto.Id = newId;
                    }
                }
            }
            return dto;
        }

        public async Task UpdateAsync(PersonDto dto)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(_queries.Update, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", dto.Id);
                    AddPersonParameters(command, dto);

                    await connection.OpenAsync();
                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(_queries.SoftDelete, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", id);

                    await connection.OpenAsync();
                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public Task<PersonDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<PersonDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<PersonDto> AddAsync(PersonDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(PersonDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}