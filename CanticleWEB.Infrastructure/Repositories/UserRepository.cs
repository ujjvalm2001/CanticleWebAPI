using CanticleWEB.Application.Common;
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
            var sql = "SELECT Name FROM Users";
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
                parameters.Add("@Password", encPass);
                parameters.Add("@OUTRES", dbType: DbType.String, size: 50, direction: ParameterDirection.Output);
                var user = await connection.QueryFirstOrDefaultAsync<User>(
                    "VerifyByUserNamePassword",
                    parameters,
                    commandType: System.Data.CommandType.StoredProcedure);

                if (user == null)
                {
                    return null;
                }
                //await UpdateLastLoginAsync(user.Id);

                return user;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error validating user: {ex.Message}", ex);
            }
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





    }

}
