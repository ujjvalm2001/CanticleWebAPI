using CanticleWEB.Application.DTOs;
using CanticleWEB.Application.Interfaces;
using CanticleWEB.Domain.Models;
using CanticleWEB.Infrastructure.Data;
using Dapper;
using System.Data;

namespace CanticleWEB.Infrastructure.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly DapperContext _context;

        public CompanyRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<List<CompanyDto>> GetCompaniesByUserAsync(string userId, int compId)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@UserID", userId);
                parameters.Add( "@OutRes",dbType: DbType.String, size: 50,direction: ParameterDirection.Output);

                var companies = await connection.QueryAsync<CompanyDto>(
                    "CompanyByUserName",
                    parameters,
                    commandType: System.Data.CommandType.StoredProcedure
                );

                return companies.ToList(); 
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching companies for user {userId}", ex);
            }
        }
    }
}
