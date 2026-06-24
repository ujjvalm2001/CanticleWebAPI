using CanticleWEB.Application.DTOs.FieldOfficer;
using CanticleWEB.Application.Interfaces.FieldOfficer;
using CanticleWEB.Domain.Models;
using CanticleWEB.Domain.Models.FieldOfficer;
using CanticleWEB.Domain.Models.FieldOfficer.Transaction;
using CanticleWEB.Infrastructure.Data;
using Dapper;
using System.Data;

namespace CanticleWEB.Infrastructure.Repositories.FieldOfficer;

public class FoRepository : IFoRepository
{
    private readonly DapperContext _context;

    public FoRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<FoLogin?> CheckIsFoLoginAsync(int userId, int compId)
    {
        using var connection = _context.CreateConnection();

        var parameters = new DynamicParameters();
        parameters.Add("@userid", userId);
        parameters.Add("@compid", compId);

        var result = await connection.QueryFirstOrDefaultAsync<FoLogin>(
            "sp_ChkFOUser",
            parameters,
            commandType: System.Data.CommandType.StoredProcedure
        );

        return result;
    }


    public async Task<FoDashboardDataDto> GetFoDashBoardDataAsync(  int compId, int foCode, int branchCode)
    {
        try {
            using var conn = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@FoCode", foCode);
            parameters.Add("@CompId", compId);
            parameters.Add("@BranchCode", branchCode);

            using var multi = await conn.QueryMultipleAsync(
                "FoStockDashboard_Inv",
                parameters,
                commandType: CommandType.StoredProcedure);

            var dashboard = await multi.ReadFirstAsync<FoDashboardDataDto>();

            dashboard.Items = (await multi.ReadAsync<LowStockItemDto>()).ToList();

            return dashboard;

        } catch (Exception) {
            throw;
        }
       
    }


}
