using CanticleWEB.Application.Common;
using CanticleWEB.Application.DTOs;
using CanticleWEB.Application.Interfaces;
using CanticleWEB.Domain.Models;
using CanticleWEB.Infrastructure.Data;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanticleWEB.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DapperContext _context;

        public UserRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<string>> GetUsersAsync()
        {
            var sql = "SELECT Name FROM UserAccounts";
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<string>(sql);
        }

        public async Task<User?> ValidateUserAsync(string userId, string password)
        {
            try
            {
                using var connection = _context.CreateConnection();
              //  string decPass = Util.EncryptPword(password);
                string encPass =Util.EncryptPword(password);
                var parameters = new DynamicParameters();
                parameters.Add("@UserID", userId);
                parameters.Add("@UserPassword", encPass);
                //parameters.Add("@OUTRES", dbType: DbType.String, size: 50, direction: ParameterDirection.Output);
                var user = await connection.QueryFirstOrDefaultAsync<User>(
                    "VerifyUserPassword",
                    parameters,
                    commandType: System.Data.CommandType.StoredProcedure);

                if (user == null)
                {
                    return null;
                }
               

                return user;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error validating user: {ex.Message}", ex);
            }
        }

        public async Task<User> InsertUserAsync(UserCreateDto dto)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            //parameters.Add("@ID", dto.ID);
            parameters.Add("@UserName", dto.UserName);
            parameters.Add("@UserID", dto.UserID);
            parameters.Add("@UserPassword", dto.UserPassword);
            parameters.Add("@IsActive", dto.IsActive);
            parameters.Add("@EmpCode", dto.EmpCode);
            parameters.Add("@CompID", dto.CompID);
            parameters.Add("@CompGroupID", dto.CompGroupID);
            parameters.Add("@RoleName", dto.RoleName);
            parameters.Add("@FaceRecognitionId", dto.FaceRecognitionId);
            parameters.Add("@ModifiedByUserID", dto.ModifiedByUserID);
            parameters.Add("@CreatedDate", dto.CreatedDate);
            parameters.Add("@ModifiedDate", dto.ModifiedDate);
            parameters.Add("@CreatedByUserID", dto.CreatedByUserID);
           
    
            var user = await connection.ExecuteScalarAsync<User>(
                "InsertUserDetail", 
                parameters,
                commandType: CommandType.StoredProcedure);

            return user;
        }

        public async Task<string> UpdateUserAsync(UserUpdateDto dto)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@UserAccountsID", dto.UserAccountsID);
            parameters.Add("@UserName", dto.UserName);
            parameters.Add("@RoleName", dto.RoleName);
            parameters.Add("@UserID", dto.UserID);
            parameters.Add("@UserPassword", dto.UserPassword);
            parameters.Add("@IsActive", dto.IsActive);
            parameters.Add("@EmpCode", dto.EmpCode);
            parameters.Add("@CompID", dto.CompID);
            parameters.Add("@CompGroupID", dto.CompGroupID);
            parameters.Add("@FaceRecognitionId", dto.FaceRecognitionId);
            parameters.Add("@ModifiedByUserID", dto.ModifiedByUserID);
            parameters.Add("@CreatedDate", dto.CreatedDate);
            parameters.Add("@ModifiedDate", dto.ModifiedDate);
            parameters.Add("@CreatedByUserID", dto.CreatedByUserID);


            var user = await connection.ExecuteScalarAsync<string>(
                "UpdateUserDetail",
                parameters,
                commandType: CommandType.StoredProcedure);

            return user;
        }


        private async Task UpdateLastLoginAsync(int userId)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);
                parameters.Add("@LastLoginAt", DateTime.UtcNow);

                await connection.ExecuteAsync(
                    "sp_UpdateLastLogin",
                    parameters,
                    commandType: System.Data.CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating last login: {ex.Message}");
            }
        }



        public async Task SaveOtpAsync(string userId, string email, string otp, DateTime expiry, int compId)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@UserID", userId);
                parameters.Add("@Email", email);
                parameters.Add("@Otp", otp);
                parameters.Add("@ExpiryAt", expiry);
                parameters.Add("@CompId",compId);

                await connection.ExecuteAsync(
                    "sp_SaveUserPasswordOtp",
                    parameters,
                    commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in saving OTP: {ex.Message}", ex);
            }
        }


        public async Task<bool> VerifyOtpAsync(string email, string otp, int compId)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@Email", email);
                parameters.Add("@Otp", otp);
                parameters.Add("@CompId", compId);
                parameters.Add("@IsValid", dbType: DbType.Boolean, direction: ParameterDirection.Output);

                await connection.ExecuteAsync(
                    "sp_VerifyUserPasswordOtp",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return parameters.Get<bool>("@IsValid");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in verifying OTP: {ex.Message}", ex);
            }
        }


        public async Task UpdatePasswordAsync(string userId, string newPassword, int compId)
        {
            try
            {
                using var connection = _context.CreateConnection();

                string encPass = Util.EncryptPword(newPassword);

                var parameters = new DynamicParameters();
                parameters.Add("@UserID", userId);
                parameters.Add("@PasswordHash", encPass);
                parameters.Add("@CompId", compId);

                await connection.ExecuteAsync(
                    "sp_UpdateUserPassword",
                    parameters,
                    commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in update password: {ex.Message}", ex);
            }
        }

        public async Task<string> InsertUnitAsync(UnitMaster dto)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Action", "INSERT");
            parameters.Add("@Unitcode", 0);
            parameters.Add("@UnitName", dto.UnitName);
            parameters.Add("@BranchCode", dto.BranchCode);
            parameters.Add("@UnitAddress", dto.UnitAddress);
            parameters.Add("@Latitude", dto.Latitude);
            parameters.Add("@Longitude", dto.Longitude);
            parameters.Add("@CompId", dto.CompId);
            parameters.Add("@ShiftDetails", dto.ShiftDetails);
            parameters.Add("@CreatedByUserID", dto.CreatedByUserID);
            //parameters.Add("@CreatedDate", dto.CreatedDate);
            parameters.Add("@Status", dto.Status);

            var user = await connection.ExecuteScalarAsync<string>(
                "sp_UnitDetails",
                parameters,
                commandType: CommandType.StoredProcedure);

            return user;
        }


        public async Task<string> ModifyUnitAsync(UnitMaster dto)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Action", "UPDATE");
            parameters.Add("@Unitcode", dto.Unitcode);
            parameters.Add("@UnitName", dto.UnitName);
            parameters.Add("@BranchCode", dto.BranchCode);
            parameters.Add("@UnitAddress", dto.UnitAddress);
            parameters.Add("@Latitude", dto.Latitude);
            parameters.Add("@Longitude", dto.Longitude);
            parameters.Add("@CompId", dto.CompId);
            parameters.Add("@ShiftDetails", dto.ShiftDetails);
            parameters.Add("@CreatedByUserID", dto.CreatedByUserID);
           //parameters.Add("@ModifiedDate", dto.ModifiedDate);
            parameters.Add("@Status", dto.Status);


            var user = await connection.ExecuteScalarAsync<string>(
                "sp_UnitDetails",
                parameters,
                commandType: CommandType.StoredProcedure);

            return user;
        }



        public async Task<string> InsertEmpAsync(EMPMasterDto dto)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            //var parameters = new DynamicParameters();
            //parameters.Add("@EmpName", dto.EmpName);
            //parameters.Add("@FatherName", dto.FatherName);
            //parameters.Add("@MotherName", dto.MotherName);
            //parameters.Add("@Dob", dto.Dob);
            //parameters.Add("@Gender", dto.Gender);
            //parameters.Add("@MaritalStatus", dto.MaritalStatus);
            //parameters.Add("@Doj", dto.Doj);
            //parameters.Add("@AadharNo", dto.AadharNo);
            //parameters.Add("@EmpCategory", dto.EmpCategory);
            //parameters.Add("@Designation", dto.Designation);
            //parameters.Add("@UnitCode", dto.UnitCode);
            //parameters.Add("@CompId", dto.CompId);
            //parameters.Add("@CreatedByUserID", dto.CreatedByUserID);


            var user = await connection.ExecuteScalarAsync<string>(
                "InsertUserDetail",
                parameters,
                commandType: CommandType.StoredProcedure);

            return user;
        }

        public async Task<string> ModifyEmpAsync(EmpUpdateDto dto)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            //parameters.Add("@ID", dto.ID);
            //parameters.Add("@UserName", dto.UserName);
            //parameters.Add("@UserID", dto.UserID);
            //parameters.Add("@UserPassword", dto.UserPassword);
            //parameters.Add("@IsActive", dto.IsActive);
            //parameters.Add("@EmpCode", dto.EmpCode);
            //parameters.Add("@CompID", dto.CompID);
            //parameters.Add("@CompGroupID", dto.CompGroupID);
            //parameters.Add("@RoleName", dto.RoleName);
            //parameters.Add("@FaceRecognitionId", dto.FaceRecognitionId);
            //parameters.Add("@ModifiedByUserID", dto.ModifiedByUserID);
            //parameters.Add("@CreatedDate", dto.CreatedDate);
            //parameters.Add("@ModifiedDate", dto.ModifiedDate);
            //parameters.Add("@CreatedByUserID", dto.CreatedByUserID);


            var user = await connection.ExecuteScalarAsync<string>(
                "InsertUserDetail",
                parameters,
                commandType: CommandType.StoredProcedure);

            return user;
        }
    }

}
