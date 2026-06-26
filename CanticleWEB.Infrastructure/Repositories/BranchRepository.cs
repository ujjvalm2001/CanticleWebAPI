using CanticleWEB.Application.DTOs;
using CanticleWEB.Application.Interfaces;
using CanticleWEB.Application.Requests;
using CanticleWEB.Application.Requests.FieldOfficer.Transaction;
using CanticleWEB.Domain.Models;
using CanticleWEB.Domain.Models.FieldOfficer.Transaction;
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
    public class BranchRepository:IBranchRepository
    {
        private readonly DapperContext _context;


        public BranchRepository(DapperContext context)
        {
            _context = context;
        }
        public async Task<List<BranchDto>> GetUserBranchAsync(int userId,int compId, string userRole)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@UserID", userId);
                parameters.Add("@UserRolls", userRole);
                parameters.Add("@CompID", compId);
                var Branchces = await connection.QueryAsync<BranchDto>(
                    "GetBranchNameAccordingUsers", 
                    parameters,
                    commandType: System.Data.CommandType.StoredProcedure
                );

                return Branchces.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching User Branch ", ex); 
            }
        }


        public async Task<List<BranchStockDto>> GetBranchStockAsync(int compId, BranchStockRequest request)
        { 
            using var connection = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@CompId", compId);
            parameters.Add("@BranchCode", request.BranchCode);
            parameters.Add("@ItemCode", request.ItemCode);
            parameters.Add("@SizeCode", request.SizeCode);
            parameters.Add("@ColorCode", request.ColorCode);
            parameters.Add("@MakeCode", request.MakeCode);
            parameters.Add("@MeasureUnitCode", request.MeasureUnitCode);

            var result = await connection.QueryAsync<BranchStockDto>(
                "SelectBranchItemStockSPForIndent",
                parameters,
                commandType: System.Data.CommandType.StoredProcedure
            );

            return result.ToList();
        }

    }
}
