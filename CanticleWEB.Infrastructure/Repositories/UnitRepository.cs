using CanticleWEB.Application.DTOs;
using CanticleWEB.Application.Interfaces;
using CanticleWEB.Domain.Models;
using CanticleWEB.Infrastructure.Data;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanticleWEB.Infrastructure.Repositories
{
    public class UnitRepository:IUnitRepository
    {
        private readonly DapperContext _context;
        public UnitRepository(DapperContext context)
        {
            _context = context;
        }
        public async Task<List<UnitDto>> GetUnitForBranch(int branchCode, int compId)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@BranchCode", branchCode);
                parameters.Add("@ComId", compId);
                var Units = await connection.QueryAsync<UnitDto>(
                    "SearchUnitforBranch",
                    parameters,
                    commandType: System.Data.CommandType.StoredProcedure
                );

                return Units.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching Branch Unit ", ex);
            }
        }

    }


}
