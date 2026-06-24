using CanticleWEB.Application.DTOs.FieldOfficer.DashBoard;
using CanticleWEB.Application.Interfaces.FieldOfficer.Dashboard;
using CanticleWEB.Domain.Models.FieldOfficer.Dashboard;
using CanticleWEB.Infrastructure.Data;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace CanticleWEB.Infrastructure.Repositories.FieldOfficer.Dashboard
{
    public class IndentDashBoardRepository : IIndentDashBoardRepository
    {
        private readonly DapperContext _context;

        public IndentDashBoardRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<List<IndentDashBoardDto>> GetAllIndentAsync(int foCode, int compId)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@userid", foCode);
            parameters.Add("@compid", compId);

            var result = await connection.QueryAsync<IndentDashBoardDto>(
                "sp_getAllIndent",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result?.ToList() ?? new List<IndentDashBoardDto>();
        }
        public async Task<List<IndentDashBoardDto>> GetPendingIndentUserWiseAsync(int foCode, int compId)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@userid", foCode);
            parameters.Add("@compid", compId);

            var result = await connection.QueryAsync<IndentDashBoardDto>(
                "sp_getindentrequestFoToBranch",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result?.ToList() ?? new List<IndentDashBoardDto>();
        }
        public async Task<List<IndentDashBoardDto>> GetApprovedIndentUserWiseAsync(int foCode, int compId)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@userid", foCode);
            parameters.Add("@compid", compId);

            var result = await connection.QueryAsync<IndentDashBoardDto>(
                "sp_getindentApprovedFoToBranch",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result?.ToList() ?? new List<IndentDashBoardDto>();
        }

        public async Task<List<IndentDashBoardDto>> GetRejectedIndentUserWiseAsync(int foCode, int compId)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@userid", foCode);
            parameters.Add("@compid", compId);

            var result = await connection.QueryAsync<IndentDashBoardDto>(
                "sp_GetIndentRejectedFoToBranch",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result?.ToList() ?? new List<IndentDashBoardDto>();
        }
    }
}
